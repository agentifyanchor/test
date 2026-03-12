# Étape 1 : Build .NET
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copie des fichiers projet et restauration
COPY agent/agent.csproj ./
RUN dotnet restore

# Copie du reste du code et build
COPY agent/ ./
RUN dotnet publish -c Release -o /app/publish

# Étape 2 : Runtime final
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

# Injection du prompt (Fera partie du flux CD)
RUN mkdir -p prompts
COPY agent/prompts/active_prompt.txt prompts/

# Exposition du port
EXPOSE 8080
ENTRYPOINT ["dotnet", "agent.dll"]