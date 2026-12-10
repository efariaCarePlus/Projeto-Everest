using Microsoft.Playwright;

namespace CarePlusClinica.Scr.Pages
{
    public static class PacientesPage
    {
        // Locators
        public static ILocator InputNomeCompleto(IPage page) => page.Locator("#pac-nome");
        public static ILocator InputCarteirinha(IPage page) => page.Locator("#pac-carteirinha");
        public static ILocator InputCpf(IPage page) => page.Locator("#pac-cpf");
        public static ILocator SelectPlanoAns(IPage page) => page.Locator("#pac-plano");
        public static ILocator InputDescricao(IPage page) => page.Locator("#pac-descricao");
        public static ILocator CheckBoxCarencia(IPage page) => page.Locator("#pac-carencia");
        public static ILocator ButtonSalvarPaciente(IPage page) => page.Locator("section.cp-card form button[type='submit']");
        public static ILocator ButtonGerarCpfValido(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "🎲 Gerar CPF Válido" });
        public static ILocator ButtonGerarCarteirinha(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "🔄 Gerar Carteirinha" });
        public static ILocator ButtonPreencherExemploValido(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "✨ Preencher Exemplo Válido" });
        public static ILocator InputBuscarPaciente(IPage page) => page.Locator("#pac-busca-input");
        public static ILocator ButtonLimparBusca(IPage page) => page.GetByRole(AriaRole.Button, new() { Name = "✖ Limpar Busca" });
        public static ILocator ElementContadorFiltro(IPage page) => page.Locator(".cp-search-bar .state-pill");
        public static ILocator ElementAlertaFeedback(IPage page) => page.Locator("section.cp-card div").Filter(new() { Has = page.GetByRole(AriaRole.Button, new() { Name = "✖ Fechar" }) }).First;
        public static ILocator ElementTabelaPacientes(IPage page) => page.Locator("section.cp-card table");
    }
}
