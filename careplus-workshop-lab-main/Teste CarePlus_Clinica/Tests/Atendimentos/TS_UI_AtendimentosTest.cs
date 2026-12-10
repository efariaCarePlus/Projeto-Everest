using System;
using System.Threading.Tasks;
using CarePlusClinica.Scr.Helpers;
using CarePlusClinica.Scr.Pages;
using static CarePlusClinica.Scr.Pages.AtendimentosPage;
using CarePlusClinica.TestesFuncionais.Support;
using Microsoft.Playwright;
using Xunit;
using xRetry;

namespace CarePlusClinica.TestesFuncionais.Atendimentos
{
    [Collection("PlaywrightCollection")]
    public class TS_UI_AtendimentosTest
    {
        private readonly IPage _page;

        public TS_UI_AtendimentosTest(SetUpTearDown fixture)
        {
            _page = fixture.Page;
            TestReporting.Begin(fixture);
        }

        [Trait("TestCaseId", "CP-ATE-01")]
        [RetryFact(2)]
        public async Task TF_01_PreencherExemploESimularPreviaLivreEscolhaSemPersistir()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "1. Atendimentos & Reembolso");
                var linhasAntes = await ElementLinhasTabelaAtendimentos(_page).CountAsync();

                await ActionsHelper.ClicarAsync(ButtonPreencherExemploLivreEscolha(_page));
                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Exemplo de Atendimento (Livre Escolha — Reembolso ANS RN 566) preenchido!");

                await ActionsHelper.ClicarAsync(ButtonSimularPrevia(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Prévia ANS RN 566 simulada com sucesso (Idempotente — sem gravar no banco): Modalidade LIVRE_ESCOLHA_REEMBOLSO | Reembolso Estimado: R$ 450.00");

                await ActionsHelper.ValidarVisivelAsync(ElementBannerPreviaSimulada(_page));
                await ActionsHelper.ValidarTextoAsync(ElementBannerPreviaSimulada(_page), "Prévia Simulada (não persistida):");
                await ActionsHelper.ValidarTextoAsync(ElementBannerPreviaSimulada(_page), "EM_PREVIA_REEMBOLSO");

                var linhasDepois = await ElementLinhasTabelaAtendimentos(_page).CountAsync();
                Assert.Equal(linhasAntes, linhasDepois);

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

        [Trait("TestCaseId", "CP-ATE-02")]
        [RetryFact(2)]
        public async Task TF_02_RegistrarAtendimentoLivreEscolhaComTetoContratualEMensagem()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "1. Atendimentos & Reembolso");
                var linhasAntes = await ElementLinhasTabelaAtendimentos(_page).CountAsync();

                await ActionsHelper.ClicarAsync(ButtonPreencherExemploLivreEscolha(_page));
                await ActionsHelper.PreencherAsync(InputValorRecibo(_page), "500");
                await ActionsHelper.ClicarAsync(ButtonRegistrarAtendimento(_page));

                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "registrado e gravado com sucesso! Modalidade: LIVRE_ESCOLHA_REEMBOLSO | Reembolso Estimado: R$ 450.00 | Status: EM_PREVIA_REEMBOLSO.");

                await ActionsHelper.ValidarTextoAsync(ElementTabelaAtendimentos(_page), "LIVRE_ESCOLHA_REEMBOLSO");
                await ActionsHelper.ValidarTextoAsync(ElementTabelaAtendimentos(_page), "EM_PREVIA_REEMBOLSO");

                var linhasDepois = await ElementLinhasTabelaAtendimentos(_page).CountAsync();
                Assert.Equal(linhasAntes + 1, linhasDepois);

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

        [Trait("TestCaseId", "CP-ATE-03")]
        [RetryFact(2)]
        public async Task TF_03_RegistrarAtendimentoRedeReferenciadaComReembolsoZero()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "1. Atendimentos & Reembolso");

                var opcaoRedeRef = SelectMedico(_page).Locator("option").Filter(new() { HasText = "Dra. Helena Vasconcelos" }).First;
                var valRedeRef = await opcaoRedeRef.GetAttributeAsync("value");
                Assert.False(string.IsNullOrWhiteSpace(valRedeRef));

                await ActionsHelper.SelecionarOpcaoAsync(SelectMedico(_page), valRedeRef!);
                await ActionsHelper.PreencherAsync(InputValorRecibo(_page), "320");
                await ActionsHelper.ClicarAsync(ButtonRegistrarAtendimento(_page));

                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Modalidade: REDE_REFERENCIADA | Reembolso Estimado: R$ 0.00 | Status: REALIZADO.");
                await ActionsHelper.ValidarTextoAsync(ElementTabelaAtendimentos(_page), "REDE_REFERENCIADA");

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

        [Trait("TestCaseId", "CP-ATE-04")]
        [RetryFact(2)]
        public async Task TF_04_ValidarMensagensNegativasValorReciboZeroENegativo()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "1. Atendimentos & Reembolso");

                await ActionsHelper.PreencherAsync(InputValorRecibo(_page), "0");
                await ActionsHelper.ClicarAsync(ButtonSimularPrevia(_page));
                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Selecione um Paciente, Médico, Código TUSS e informe um Valor do Recibo maior que R$ 0,00 para simular a prévia.");

                await ActionsHelper.PreencherAsync(InputValorRecibo(_page), "-25");
                await ActionsHelper.ClicarAsync(ButtonRegistrarAtendimento(_page));
                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Selecione um Paciente, Médico, Código TUSS e informe um Valor do Recibo maior que R$ 0,00.");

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
