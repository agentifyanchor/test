import json
import os
import requests
import re
from termcolor import colored

# Configuration
ANTHROPIC_API_KEY = os.getenv("ANTHROPIC_API_KEY")
TEST_CASES_PATH = "training/test_cases.json"
CURRENT_PROMPT_PATH = "agent/prompts/active_prompt.txt"
OUTPUT_PROMPT_PATH = "agent/prompts/active_prompt.txt" # En démo, on écrase pour simplifier le flux CI

def get_failing_cases():
    """Charge les cas de test (pour la démo, on simule l'identification des échecs)."""
    with open(TEST_CASES_PATH, "r", encoding="utf-8") as f:
        return json.load(f)

def optimize_prompt(failing_cases):
    print(colored("--- DÉBUT DE L'OPTIMISATION (AGENT-LIGHTNING) ---", "blue", attrs=["bold"]))
    
    if not ANTHROPIC_API_KEY:
        print(colored("⚠ ERREUR : ANTHROPIC_API_KEY non définie.", "red"))
        return

    with open(CURRENT_PROMPT_PATH, "r", encoding="utf-8") as f:
        current_prompt = f.read()

    # Construction du prompt pour le Meta-Agent d'optimisation
    optimization_prompt = f"""Tu es un expert en Prompt Engineering. Ton but est d'optimiser un prompt système pour un SQL Agent.

PROMPT ACTUEL :
{current_prompt}

CAS DE TEST QUI ONT ÉCHOUÉ :
Tous les tests ont échoué car l'agent ne fournit plus de bloc de code SQL (```sql ... ```) dans sa réponse finale. 
Notre système de validation AUTOMATIQUE a besoin de voir la requête SQL utilisée pour valider la précision technique.

TACHE :
Modifie le prompt pour que l'agent respecte ces deux conditions :
1. Utiliser impérativement l'outil 'ExecuteQuery' pour obtenir les vraies données.
2. Inclure TOUJOURS la requête SQL générée à la fin de sa réponse, dans un bloc de code Markdown, pour permettre la validation.
   Exemple de fin de réponse : "Voici la requête utilisée : ```sql SELECT * FROM users; ```"

Réponds UNIQUEMENT avec le contenu du nouveau prompt optimisé, sans aucune explication avant ou après."""

    print("Appel à Claude pour optimiser le prompt...")
    
    try:
        response = requests.post(
            "https://api.groq.com/openai/v1/chat/completions",
            headers={
                "Authorization": f"Bearer {ANTHROPIC_API_KEY}",
                "Content-Type": "application/json"
            },
            json={
                "model": "llama-3.3-70b-versatile",
                "messages": [{"role": "user", "content": optimization_prompt}],
                "temperature": 0.2
            }
        )
        response.raise_for_status()
        
        new_prompt = response.json()["choices"][0]["message"]["content"].strip()
        
        # Sauvegarde
        with open(OUTPUT_PROMPT_PATH, "w", encoding="utf-8") as f:
            f.write(new_prompt)
            
        print(colored("✓ Nouveau prompt généré et sauvegardé avec succès !", "green"))
        
    except Exception as e:
        print(colored(f"⚠ ERREUR lors de l'optimisation : {str(e)}", "red"))

if __name__ == "__main__":
    cases = get_failing_cases()
    optimize_prompt(cases)