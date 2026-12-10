using Microsoft.Playwright;

namespace CarePlusClinica.Scr.Pages
{
    public static class AtendimentosPage
    {
        // Locators
        public static ILocator SelectPaciente(IPage page) => page.Locator("select[name='idPaciente']");
        public static ILocator SelectMedico(IPage page) => page.Locator("select[name='idMedico']");
        public static ILocator SelectCodigoTuss(IPage page) => page.Locator("select[name='codigoTuss']");
        public static ILocator InputValorRecibo(IPage page) => page.Locator("input[name='valorCobradoRecibo']");
        public static ILocator ButtonRegistrarAtendimento(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "✅ Registrar Atendimento" });
        public static ILocator ButtonSimularPrevia(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "🧪 Simular Prévia (Sem Persistir)" });
        public static ILocator ButtonPreencherExemploLivreEscolha(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "✨ Preencher Exemplo Livre Escolha" });
        public static ILocator ElementAlertaFeedback(IPage page) => page.Locator("section.cp-card form ~ div:not(.sdlc-banner-alert)").First;
        public static ILocator ElementBannerPreviaSimulada(IPage page) => page.Locator(".sdlc-banner-alert");
        public static ILocator ElementTabelaAtendimentos(IPage page) => page.Locator("section.cp-card table");
        public static ILocator ElementLinhasTabelaAtendimentos(IPage page) => page.Locator("section.cp-card table tbody tr");
    }
}
