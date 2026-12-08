using System;
using System.Threading.Tasks;
using CarePlusClinica.Core;
using CarePlusClinica.Scr.Helpers;
using CarePlusClinica.TestesFuncionais.Support;
using Microsoft.Playwright;
using Xunit;
using xRetry;

namespace CarePlusClinica.TestesFuncionais.Smoke
{
    [Collection("PlaywrightCollection")]
    public class TS_UI_InfraestruturaBaseTest
    {
        private readonly IPage _page;

        public TS_UI_InfraestruturaBaseTest(SetUpTearDown fixture)
        {
            _page = fixture.Page;
            TestReporting.Begin(fixture);
        }

        [Trait("TestCaseId", "CP-SMOKE-01")]
        [RetryFact(1)]
        public async Task TF_01_ValidarCarregamentoPortalENavegacaoSeisAbas()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                Assert.StartsWith("http://localhost:5000", ConfigLoader.BaseURL, StringComparison.OrdinalIgnoreCase);

                await NavegacaoPortalHelper.AbrirPortalInicialAsync(_page);

                var tituloPortal = _page.Locator("header.cp-header h1");
                await ActionsHelper.ValidarVisivelAsync(tituloPortal);
                await ActionsHelper.ValidarTextoAsync(tituloPortal, "Care Plus — Gestão Clínica & Prévia de Reembolso (ANS RN 566)");

                var abasEsperadas = new[]
                {
                    "1. Atendimentos & Reembolso",
                    "2. Pacientes",
                    "3. Médicos",
                    "4. Procedimentos TUSS",
                    "5. Command Center SDLC IA",
                    "6. Containers dos Agentes"
                };

                foreach (var aba in abasEsperadas)
                {
                    await NavegacaoPortalHelper.SelecionarAbaAsync(_page, aba);
                    var botaoAtivo = _page.Locator("nav.cp-tabs button.active");
                    await ActionsHelper.ValidarTextoAsync(botaoAtivo, aba);
                }

                success = true;
            }
            catch (Exception ex)
            {
                capturedEx = ex;
                throw;
            }
            finally
            {
                await TestReporting.EndAsync(_page, success, capturedEx);
            }
        }
    }
}
