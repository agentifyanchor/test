# Script de test manuel pour le SQL Agent

$api_url = "http://localhost:8080/api/query"

function Ask-Agent {
    param([string]$question)
    
    Write-Host "Question: $question" -ForegroundColor Cyan
    
    $body = @{ query = $question } | ConvertTo-Json
    
    try {
        $response = Invoke-RestMethod -Uri $api_url -Method Post -Body $body -ContentType "application/json"
        Write-Host "Réponse de l'agent:" -ForegroundColor Green
        Write-Host $response.answer
        Write-Host ""
    } catch {
        Write-Host "ERREUR lors de l'appel à l'API. Assurez-vous que l'agent tourne sur le port 8080." -ForegroundColor Red
        Write-Host $_.Exception.Message
    }
}

Write-Host "--- TEST SQL AGENT ---" -ForegroundColor Yellow
Write-Host "Assurez-vous d'avoir lancé : docker-compose up -d postgres"
Write-Host "Et d'avoir lancé l'agent : dotnet run --project agent"
Write-Host ""

# Exemple de questions
# Ask-Agent "Affiche tous les utilisateurs inscrits."
# Ask-Agent "Quel est le produit le plus cher ?"
# Ask-Agent "Combien de commandes ont été passées au total ?"