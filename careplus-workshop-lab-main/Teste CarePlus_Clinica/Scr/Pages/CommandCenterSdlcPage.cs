using Microsoft.Playwright;

namespace CarePlusClinica.Scr.Pages
{
    public static class CommandCenterSdlcPage
    {
        // Locators
        public static ILocator ElementBannerDemo(IPage page) => page.Locator(".sdlc-demo-banner");
        public static ILocator ElementGridKpis(IPage page) => page.Locator(".sdlc-kpi-grid");
        public static ILocator ButtonReiniciarSimulacaoHil(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "Reiniciar Simulação do Zero (HIL 1 ➔ HIL 6)" });
        public static ILocator InputBuscaAzureBoards(IPage page) => page.Locator("input[name='buscaAdoInput']");
        public static ILocator ButtonBuscarAzureBoards(IPage page) => page.Locator(".flows-selector-panel button").Filter(new() { HasText = "Buscar / Listar Últimos AB#" }).First;
        public static ILocator ElementBannerMensagemDashboard(IPage page) => page.Locator(".sdlc-banner-alert");
        public static ILocator ButtonVisaoDiagrama01(IPage page) => page.Locator(".diagram-tabs button").Filter(new() { HasText = "Diagrama 01" });
        public static ILocator ButtonVisaoDiagrama02(IPage page) => page.Locator(".diagram-tabs button").Filter(new() { HasText = "Diagrama 02" });
        public static ILocator ButtonVisaoGradeEtapas(IPage page) => page.Locator(".diagram-tabs button").Filter(new() { HasText = "Grade Detalhada das 7 Etapas" });
        public static ILocator ButtonVisaoArtefatos(IPage page) => page.Locator(".diagram-tabs button").Filter(new() { HasText = "Entregas, Racional" });
        public static ILocator ButtonVisaoSreLearner(IPage page) => page.Locator(".diagram-tabs button").Filter(new() { HasText = "SRE Auto-Aprendiz" });
        public static ILocator ButtonVisaoGovernanca(IPage page) => page.Locator(".diagram-tabs button").Filter(new() { HasText = "Skills, Prompts" });
        public static ILocator ElementPainelGovernanca(IPage page) => page.Locator(".gov-studio-panel");
        public static ILocator ButtonSubAbaSourceTwins(IPage page) => page.Locator(".gov-subtabs button").Filter(new() { HasText = "Source Twins OKF" });
        public static ILocator ButtonSubAbaScripts(IPage page) => page.Locator(".gov-subtabs button").Filter(new() { HasText = "Verificadores" });
        public static ILocator ButtonNovaSourceTwin(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "➕ Nova Source Twin (HIL)" });
        public static ILocator ButtonEnviarSourceTwin(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "📨 Enviar Source Twin p/ Aprovação HIL" });
        public static ILocator ButtonNovoScriptReutilizavel(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "➕ Sugerir Novo Script Reutilizável" });
        public static ILocator ButtonEnviarScript(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "📨 Enviar Script p/ Aprovação HIL" });
        public static ILocator ElementBannerFeedbackGovernanca(IPage page) => page.Locator(".gov-feedback-banner");
    }
}
