using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace CarePlusClinica.Scr.Helpers
{
    public static class VarGlobalHelper
    {
        private static readonly ConcurrentDictionary<string, object> _variables = new(StringComparer.OrdinalIgnoreCase);

        public static T Definir<T>(string nome, T valor)
        {
            _variables[nome] = valor!;
            return valor;
        }

        public static T Set<T>(string name, T value) => Definir(name, value);

        public static T Obter<T>(string nome, T valorPadrao = default!)
        {
            if (_variables.TryGetValue(nome, out var obj) && obj is T typedVal)
            {
                return typedVal;
            }
            return valorPadrao;
        }

        public static T Get<T>(string name, T defaultValue = default!) => Obter(name, defaultValue);

        public static T GravarVariavelFixa<T>(string nome, T valor) => Definir(nome, valor);

        public static string GravarVariavelEstatica(string nome, string prefixo = "Dado")
        {
            string valorDinamico = $"{prefixo}_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString()[..4]}";
            Definir(nome, valorDinamico);
            return valorDinamico;
        }

        public static async Task<string> CapturarEArmazenarElementoAsync(ILocator locator, string nomeVariavel)
        {
            string text;
            try
            {
                text = await locator.InputValueAsync();
            }
            catch
            {
                text = (await locator.TextContentAsync()) ?? string.Empty;
            }
            text = text.Trim();
            Definir(nomeVariavel, text);
            return text;
        }

        public static void LimparTudo() => _variables.Clear();
    }
}
