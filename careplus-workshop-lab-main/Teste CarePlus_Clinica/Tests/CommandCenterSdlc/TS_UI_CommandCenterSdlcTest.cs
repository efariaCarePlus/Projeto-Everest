using System;
using System.Threading.Tasks;
using CarePlusClinica.Scr.Helpers;
using CarePlusClinica.Scr.Pages;
using static CarePlusClinica.Scr.Pages.CommandCenterSdlcPage;
using CarePlusClinica.TestesFuncionais.Support;
using Microsoft.Playwright;
using Xunit;
using xRetry;

namespace CarePlusClinica.TestesFuncionais.CommandCenterSdlc
{
    [Collection("PlaywrightCollection")]
    public class TS_UI_CommandCenterSdlcTest
    {
        private readonly IPage _page;

        public TS_UI_CommandCenterSdlcTest(SetUpTearDown fixture)
        {
            _page = fixture.Page;
            TestReporting.Begin(fixture);
        }

        [Trait("TestCaseId", "CP-SDLC-01")]
        [RetryFact(2)]
        public async Task TF_01_ValidarBannerDemonstracaoKpisESimulacaoHil()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "5. Command Center SDLC IA");

                await ActionsHelper.ValidarVisivelAsync(ElementBannerDemo(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementBannerDemo(_page),
                    "DEMONSTRAÇÃO: dados simulados. Nenhum agente, pod, aprovação ou custo mostrado aqui é real.");

                await ActionsHelper.ValidarVisivelAsync(ElementGridKpis(_page));
                await ActionsHelper.ValidarTextoAsync(ElementGridKpis(_page), "Orquestrador Central");
                await ActionsHelper.ValidarTextoAsync(ElementGridKpis(_page), "Sub-Agentes & Papéis");

                await ActionsHelper.ClicarAsync(ButtonReiniciarSimulacaoHil(_page));
                await ActionsHelper.ValidarVisivelAsync(ElementBannerMensagemDashboard(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementBannerMensagemDashboard(_page),
                    "Modo Simulação Passo a Passo ativado (Começando na Etapa 1 / Gate HIL 1).");

                await ActionsHelper.PreencherAsync(InputBuscaAzureBoards(_page), "AB#31");
                await ActionsHelper.ClicarAsync(ButtonBuscarAzureBoards(_page));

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

        [Trait("TestCaseId", "CP-SDLC-02")]
        [RetryFact(2)]
        public async Task TF_02_AlternarVisoesDiagramasEtapasArtefatosSreEGovernanca()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "5. Command Center SDLC IA");

                await ActionsHelper.ClicarAsync(ButtonVisaoDiagrama02(_page));
                await ActionsHelper.ClicarAsync(ButtonVisaoGradeEtapas(_page));
                await ActionsHelper.ClicarAsync(ButtonVisaoArtefatos(_page));
                await ActionsHelper.ClicarAsync(ButtonVisaoSreLearner(_page));
                await ActionsHelper.ClicarAsync(ButtonVisaoGovernanca(_page));
                await ActionsHelper.ValidarVisivelAsync(ElementPainelGovernanca(_page));
                await ActionsHelper.ClicarAsync(ButtonVisaoDiagrama01(_page));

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

        [Trait("TestCaseId", "CP-SDLC-03")]
        [RetryFact(2)]
        public async Task TF_03_ValidarMensagensNegativasGovernancaSemIdentificador()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "5. Command Center SDLC IA");
                await ActionsHelper.ClicarAsync(ButtonVisaoGovernanca(_page));
                await ActionsHelper.ValidarVisivelAsync(ElementPainelGovernanca(_page));

                // 1. Tentar enviar Source Twin sem ID
                await ActionsHelper.ClicarAsync(ButtonSubAbaSourceTwins(_page));
                await ActionsHelper.ClicarAsync(ButtonNovaSourceTwin(_page));
                await ActionsHelper.ClicarAsync(ButtonEnviarSourceTwin(_page));
                await ActionsHelper.ValidarVisivelAsync(ElementBannerFeedbackGovernanca(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementBannerFeedbackGovernanca(_page),
                    "Informe o ID da Source Twin (ex: src-rn566) antes de enviar.");

                // 2. Tentar enviar Script Reutilizável sem ID/nome do arquivo
                await ActionsHelper.ClicarAsync(ButtonSubAbaScripts(_page));
                await ActionsHelper.ClicarAsync(ButtonNovoScriptReutilizavel(_page));
                await ActionsHelper.ClicarAsync(ButtonEnviarScript(_page));
                await ActionsHelper.ValidarVisivelAsync(ElementBannerFeedbackGovernanca(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementBannerFeedbackGovernanca(_page),
                    "Informe o nome/ID do script (ex: validar_ans_tuss.py) antes de enviar.");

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
