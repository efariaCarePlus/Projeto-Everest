using System;
using System.Threading.Tasks;
using CarePlusClinica.Core;
using Microsoft.Playwright;

namespace CarePlusClinica.Scr.Helpers
{
    public static class NavegacaoPortalHelper
    {
        public static async Task AbrirPortalInicialAsync(IPage page)
        {
            if (page == null) throw new ArgumentNullException(nameof(page));

            if (!page.Url.StartsWith(ConfigLoader.BaseURL, StringComparison.OrdinalIgnoreCase))
            {
                await page.GotoAsync(ConfigLoader.BaseURL);
            }

            await Assertions.Expect(page.Locator("header.cp-header h1")).ToBeVisibleAsync();
        }

        public static async Task SelecionarAbaAsync(IPage page, string textoParcialBotaoAba)
        {
            if (page == null) throw new ArgumentNullException(nameof(page));
            if (string.IsNullOrWhiteSpace(textoParcialBotaoAba))
                throw new ArgumentException("O texto da aba é obrigatório.", nameof(textoParcialBotaoAba));

            await AbrirPortalInicialAsync(page);

            var botaoAba = page.Locator("nav.cp-tabs button").Filter(new LocatorFilterOptions
            {
                HasText = textoParcialBotaoAba
            }).First;

            await ActionsHelper.ClicarAsync(botaoAba);
            await Assertions.Expect(botaoAba).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bactive\b"));
        }
    }
}
