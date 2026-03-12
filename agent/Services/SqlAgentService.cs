using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Agent.Tools;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace Agent.Services
{
    public class SqlAgentService
    {
        private readonly ChatCompletionAgent _agent;
        private readonly IMemoryCache _cache;
        private readonly Kernel _kernel;

        public SqlAgentService(
            IConfiguration config, 
            HttpClient httpClient, 
            IMemoryCache cache,
            ILoggerFactory loggerFactory)
        {
            // Lecture robuste de la clé (Groq en priorité, Anthropic en fallback)
            var apiKey = config["Groq:ApiKey"] ?? config["Anthropic:ApiKey"];
            
            if (string.IsNullOrEmpty(apiKey) || apiKey.Contains("YOUR_"))
            {
                throw new ArgumentException("API Key is missing or invalid in appsettings.json. Please check Groq:ApiKey.");
            }

            var connectionString = config.GetConnectionString("DefaultConnection");
            _cache = cache;

            // 1. Initialisation du Kernel avec Groq
            var builder = Kernel.CreateBuilder();
            builder.AddOpenAIChatCompletion(
                modelId: "llama-3.3-70b-versatile", 
                apiKey: apiKey, 
                endpoint: new Uri("https://api.groq.com/openai/v1")
            );
            
            _kernel = builder.Build();

            // 2. Outil SQL
            var dbTool = new PostgresTool(connectionString);
            _kernel.Plugins.AddFromObject(dbTool, "DatabasePlugin");
            
            // 3. Prompt système
            var promptPath = Path.Combine(AppContext.BaseDirectory, "prompts", "active_prompt.txt");
            if (!File.Exists(promptPath))
            {
                promptPath = Path.Combine(Directory.GetCurrentDirectory(), "prompts", "active_prompt.txt");
            }
            var systemPrompt = File.ReadAllText(promptPath);

            // 4. Création de l'agent unifié
            _agent = new ChatCompletionAgent
            {
                Name = "SQLAgent",
                Instructions = systemPrompt,
                Kernel = _kernel,
                Arguments = new KernelArguments(new OpenAIPromptExecutionSettings 
                { 
                    ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions 
                })
            };
        }

        public async Task<string> ProcessQueryAsync(string userQuery)
        {
            if (_cache.TryGetValue(userQuery, out string? cachedResponse))
            {
                return $"[CACHE] {cachedResponse}";
            }

            var chatHistory = new ChatHistory();
            chatHistory.AddUserMessage(userQuery);

            ChatMessageContent? lastMessage = null;
            await foreach (var response in _agent.InvokeAsync(chatHistory))
            {
                lastMessage = response;
            }

            var result = lastMessage?.Content ?? "L'agent n'a pas pu traiter votre demande.";
            _cache.Set(userQuery, result, TimeSpan.FromMinutes(10));
            return result;
        }
    }
}