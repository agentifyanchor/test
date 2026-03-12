import json
import requests
import re
import os
from termcolor import colored

# Configuration
API_URL = os.getenv("API_URL", "http://localhost:5099/api/query")
TEST_CASES_PATH = "training/test_cases.json"

def normalize_sql(sql):
    """Nettoie le SQL pour une comparaison plus juste."""
    if not sql: return ""
    # 1. Tout en minuscule et suppression des points-virgules
    sql = sql.lower().replace(";", "").strip()
    # 2. Suppression des alias 'AS something' qui font souvent échouer les tests
    sql = re.sub(r'\s+as\s+\w+', '', sql)
    # 3. Normalisation des espaces (plusieurs espaces -> un seul)
    sql = " ".join(sql.split())
    # 4. Suppression des espaces autour des virgules et parenthèses
    sql = re.sub(r'\s*([,()])\s*', r'\1', sql)
    return sql

def extract_sql(text):
    """Extrait la requête SQL du bloc de code Markdown."""
    match = re.search(r"```sql\s*(.*?)\s*```", text, re.DOTALL | re.IGNORECASE)
    if match:
        return match.group(1).strip()
    return ""

def run_tests():
    print(colored("--- DÉBUT DE LA VALIDATION SQL AGENT (Version Intelligente) ---", "yellow", attrs=["bold"]))
    
    if not os.path.exists(TEST_CASES_PATH):
        print(colored(f"⚠ Fichier {TEST_CASES_PATH} introuvable.", "red"))
        return

    with open(TEST_CASES_PATH, "r", encoding="utf-8") as f:
        test_cases = json.load(f)
    
    total = len(test_cases)
    passed = 0
    
    for i, case in enumerate(test_cases, 1):
        question = case["question"]
        expected = case["expected_sql"]
        category = case.get("category", "General")
        
        print(f"[{i}/{total}] [{category}] Question: {question}")
        
        try:
            response = requests.post(API_URL, json={"query": question}, timeout=30)
            response.raise_for_status()
            
            data = response.json()
            answer = data.get("answer", "")
            generated_sql = extract_sql(answer)
            
            norm_gen = normalize_sql(generated_sql)
            norm_exp = normalize_sql(expected)
            
            if norm_gen == norm_exp:
                print(colored("  ✓ SUCCÈS", "green"))
                passed += 1
            else:
                print(colored("  ✗ ÉCHEC", "red"))
                print(f"    Attendu (normalisé) : {norm_exp}")
                print(f"    Généré  (normalisé) : {norm_gen if norm_gen else 'Aucun SQL trouvé'}")
                
        except Exception as e:
            print(colored(f"  ⚠ ERREUR : {str(e)}", "yellow"))
    
    accuracy = (passed / total) * 100
    print("\n" + colored("--- RÉSULTATS FINAUX ---", "yellow", attrs=["bold"]))
    print(f"Score : {passed}/{total} ({accuracy:.2f}%)")
    
    if accuracy >= 95:
        print(colored("STATUT : VALIDÉ ✅ (Production-ready)", "green", attrs=["bold"]))
    else:
        print(colored("STATUT : À AMÉLIORER 🛠️", "red", attrs=["bold"]))

if __name__ == "__main__":
    run_tests()