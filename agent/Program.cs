using Microsoft.AspNetCore.Mvc;
using Agent.Services;

var builder = WebApplication.CreateBuilder(args);

// Ajout du support des fichiers JSON de config
builder.Configuration.AddEnvironmentVariables();

// Enregistrement des services indispensables
builder.Services.AddHttpClient();
builder.Services.AddMemoryCache();
builder.Services.AddLogging(l => l.AddConsole());

// Enregistrement de notre SQL Agent
builder.Services.AddSingleton<SqlAgentService>();

// Swagger pour la démo
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configuration de Swagger en dev
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ENDPOINT PRINCIPAL : Recevoir une question et retourner la réponse de l'agent
app.MapPost("/api/query", async ([FromBody] QueryRequest request, SqlAgentService agent) =>
{
    if (string.IsNullOrWhiteSpace(request.Query))
    {
        return Results.BadRequest("La question ne peut pas être vide.");
    }

    try
    {
        var response = await agent.ProcessQueryAsync(request.Query);
        return Results.Ok(new { answer = response });
    }
    catch (Exception ex)
    {
        // Debug mode: on retourne l'erreur complète
        return Results.Problem(detail: ex.ToString(), title: "Erreur interne de l'agent");
    }
})
.WithName("ExecuteAgentQuery")
.WithOpenApi();

// Endpoint de santé (très utile pour Docker/K8s/CD)
app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

app.Run();

// Modèle de requête
public record QueryRequest(string Query);