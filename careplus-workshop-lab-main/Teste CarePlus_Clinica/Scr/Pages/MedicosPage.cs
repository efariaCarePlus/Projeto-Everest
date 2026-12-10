using Microsoft.Playwright;

namespace CarePlusClinica.Scr.Pages
{
    public static class MedicosPage
    {
        // Locators
        public static ILocator InputNomeMedico(IPage page) => page.Locator("#med-nome");
        public static ILocator InputCrm(IPage page) => page.Locator("#med-crm");
        public static ILocator InputCpf(IPage page) => page.Locator("#med-cpf");
        public static ILocator InputUfCrm(IPage page) => page.Locator("#med-uf");
        public static ILocator InputEspecialidade(IPage page) => page.Locator("#med-esp");
        public static ILocator SelectRating(IPage page) => page.Locator("#med-rating");
        public static ILocator CheckBoxCredenciadoRede(IPage page) => page.Locator("#med-cred");
        public static ILocator ButtonSalvarMedico(IPage page) => page.Locator("section.cp-card form button[type='submit']");
        public static ILocator ButtonGerarCpfValido(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "🎲 Gerar CPF Válido" });
        public static ILocator ButtonPreencherExemploMedico(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "✨ Preencher Médico de Exemplo" });
        public static ILocator InputBuscarMedico(IPage page) => page.Locator("#med-busca-input");
        public static ILocator ElementContadorFiltro(IPage page) => page.Locator(".cp-search-bar .state-pill");
        public static ILocator ElementAlertaFeedback(IPage page) => page.Locator("section.cp-card > p.sdlc-subtitle + div");
        public static ILocator ElementTabelaMedicos(IPage page) => page.Locator("section.cp-card table");
    }
}
