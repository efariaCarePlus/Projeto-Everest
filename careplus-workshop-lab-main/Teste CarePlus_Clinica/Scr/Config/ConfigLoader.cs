using System;
using System.IO;

namespace CarePlusClinica.Core
{
    public static class ConfigLoader
    {
        static ConfigLoader()
        {
            TryLoadDotEnv();
        }

        public static string BaseURL => Environment.GetEnvironmentVariable("BASE_URL")
            ?? "http://localhost:5000";

        public static string UsuarioPadrao => Environment.GetEnvironmentVariable("ADMIN_USER")
            ?? "qa.automacao@careplus.com.br";

        public static (string Username, string Password) ObterUsuario(string? perfil = null)
        {
            var username = Environment.GetEnvironmentVariable("ADMIN_USER") ?? "qa.automacao@careplus.com.br";
            var password = Environment.GetEnvironmentVariable("ADMIN_PASS") ?? "local_demo";
            return (username, password);
        }

        private static void TryLoadDotEnv()
        {
            try
            {
                var candidates = new[]
                {
                    Path.Combine(AppContext.BaseDirectory, ".env"),
                    Path.Combine(Directory.GetCurrentDirectory(), ".env")
                };

                foreach (var envPath in candidates)
                {
                    if (!File.Exists(envPath)) continue;
                    foreach (var rawLine in File.ReadAllLines(envPath))
                    {
                        var line = rawLine.Trim();
                        if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#')) continue;
                        var parts = line.Split('=', 2);
                        if (parts.Length != 2) continue;
                        var key = parts[0].Trim();
                        var val = parts[1].Trim();
                        if (!string.IsNullOrWhiteSpace(key) && string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
                        {
                            Environment.SetEnvironmentVariable(key, val);
                        }
                    }
                    break;
                }
            }
            catch
            {
                // Mantém fallback seguro em memória caso .env não esteja acessível
            }
        }
    }
}
