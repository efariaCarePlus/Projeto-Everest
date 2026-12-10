using System;
using System.Threading.Tasks;
using CarePlusClinica.Scr.Helpers;
using CarePlusClinica.Scr.Pages;
using static CarePlusClinica.Scr.Pages.ContainersAgentesPage;
using CarePlusClinica.TestesFuncionais.Support;
using Microsoft.Playwright;
using Xunit;
using xRetry;

namespace CarePlusClinica.TestesFuncionais.ContainersAgentes
{
    [Collection("PlaywrightCollection")]
    public class TS_UI_ContainersAgentesTest
    {
        private readonly IPage _page;

        public TS_UI_ContainersAgentesTest(SetUpTearDown fixture)
        {
            _page = fixture.Page;
            TestReporting.Begin(fixture);
        }

        [Trait("TestCaseId", "CP-GKE-01")]
        [RetryFact(2)]
        public async Task TF_01_ValidarBannerDemoContainersPersistentesESeteCardsGvisor()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "6. Containers dos Agentes");

                await ActionsHelper.ValidarVisivelAsync(ElementBannerDemo(_page));
                await ActionsHelper.ValidarTextoAsync(ElementBannerDemo(_page), "DEMONSTRAÇÃO: dados simulados.");

                await ActionsHelper.ValidarVisivelAsync(ElementCardsContainersPersistentes(_page).First);
                var qtdPersistentes = await ElementCardsContainersPersistentes(_page).CountAsync();
                Assert.True(qtdPersistentes >= 1);

                await ActionsHelper.ValidarVisivelAsync(ElementCardsAgentesGvisor(_page).First);
                var qtdAgentes = await ElementCardsAgentesGvisor(_page).CountAsync();
                Assert.Equal(7, qtdAgentes);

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

        [Trait("TestCaseId", "CP-GKE-02")]
        [RetryFact(2)]
        public async Task TF_02_InspecionarLogsKubectlEManifestoYamlDosAgentes()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "6. Containers dos Agentes");

                await ActionsHelper.ClicarAsync(ButtonCardAgenteEtapa5A(_page));
                await ActionsHelper.ValidarVisivelAsync(ElementInspetorContainer(_page));
                await ActionsHelper.ValidarTextoAsync(ElementInspetorContainer(_page), "ETAPA 5A");
                await ActionsHelper.ValidarTextoAsync(ElementInspetorContainer(_page), "kubectl -n");
                await ActionsHelper.ValidarTextoAsync(ElementInspetorContainer(_page), "runtimeClassName: gvisor");

                await ActionsHelper.ClicarAsync(ButtonCardAgenteEtapa6(_page));
                await ActionsHelper.ValidarTextoAsync(ElementInspetorContainer(_page), "ETAPA 6");
                await ActionsHelper.ValidarTextoAsync(ElementInspetorContainer(_page), "runtimeClassName: gvisor");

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
