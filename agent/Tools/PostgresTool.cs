using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using System.ComponentModel;
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel;

namespace Agent.Tools
{
    public class PostgresTool
    {
        private readonly string _connectionString;

        public PostgresTool(string connectionString)
        {
            _connectionString = connectionString;
        }

        [KernelFunction]
        [Description("Exécute une requête SQL SELECT sur la base de données PostgreSQL et retourne les résultats.")]
        public async Task<string> ExecuteQuery(
            [Description("La requête SQL SELECT valide à exécuter")] string sql)
        {
            // Validation Lite : Sécurité basique pour la démo
            if (!sql.Trim().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
            {
                return "ERREUR : Seules les requêtes SELECT sont autorisées.";
            }

            try
            {
                using var conn = new NpgsqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new NpgsqlCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync();

                var results = new StringBuilder();
                var columnCount = reader.FieldCount;

                // En-têtes
                for (int i = 0; i < columnCount; i++)
                {
                    results.Append(reader.GetName(i)).Append(i == columnCount - 1 ? "" : " | ");
                }
                results.AppendLine();
                results.AppendLine(new string('-', 30));

                // Données
                int rowCount = 0;
                while (await reader.ReadAsync())
                {
                    rowCount++;
                    for (int i = 0; i < columnCount; i++)
                    {
                        results.Append(reader[i]?.ToString() ?? "NULL").Append(i == columnCount - 1 ? "" : " | ");
                    }
                    results.AppendLine();
                    
                    if (rowCount >= 20) break;
                }

                return rowCount == 0 ? "Aucun résultat." : results.ToString();
            }
            catch (Exception ex)
            {
                return $"ERREUR SQL : {ex.Message}";
            }
        }
    }
}