using Microsoft.Playwright;

namespace CarePlusClinica.Scr.Pages
{
    public static class ContainersAgentesPage
    {
        // Locators
        public static ILocator ElementBannerDemo(IPage page) => page.Locator(".sdlc-demo-banner");
        public static ILocator ElementCardsContainersPersistentes(IPage page) => page.Locator(".core-container-card");
        public static ILocator ElementCardsAgentesGvisor(IPage page) => page.Locator(".agent-container-card");
        public static ILocator ButtonCardAgenteEtapa5A(IPage page) => page.Locator(".agent-container-card").Filter(new() { HasText = "CONTAINER ETAPA 5A" });
        public static ILocator ButtonCardAgenteEtapa6(IPage page) => page.Locator(".agent-container-card").Filter(new() { HasText = "CONTAINER ETAPA 6" });
        public static ILocator ElementInspetorContainer(IPage page) => page.Locator(".container-deep-inspector");
    }
}
