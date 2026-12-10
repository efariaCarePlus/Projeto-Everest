using Microsoft.Playwright;

namespace CarePlusClinica.Scr.Pages
{
    public static class ProcedimentosPage
    {
        // Locators
        public static ILocator InputCodigoTuss(IPage page) => page.Locator("input[name='codigoTuss']");
        public static ILocator InputDescricaoProcedimento(IPage page) => page.Locator("input[name='descricao']");
        public static ILocator InputValorReferencia(IPage page) => page.Locator("input[name='valorRef']");
        public static ILocator ButtonCadastrarProcedimento(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "💾 Cadastrar Procedimento" });
        public static ILocator ButtonPreencherExemploProcedimento(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "✨ Preencher Procedimento de Exemplo" });
        public static ILocator ElementAlertaFeedback(IPage page) => page.Locator("section.cp-card > form + div");
        public static ILocator ElementTabelaProcedimentos(IPage page) => page.Locator("section.cp-card table");
    }
}
