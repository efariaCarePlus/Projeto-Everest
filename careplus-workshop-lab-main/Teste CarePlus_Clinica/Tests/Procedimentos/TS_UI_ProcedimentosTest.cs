using System;
using System.Threading.Tasks;
using CarePlusClinica.Scr.Data;
using CarePlusClinica.Scr.Helpers;
using CarePlusClinica.Scr.Pages;
using static CarePlusClinica.Scr.Pages.ProcedimentosPage;
using CarePlusClinica.TestesFuncionais.Support;
using Microsoft.Playwright;
using Xunit;
using xRetry;

namespace CarePlusClinica.TestesFuncionais.Procedimentos
{
    [Collection("PlaywrightCollection")]
    public class TS_UI_ProcedimentosTest
    {
        private readonly IPage _page;

        public TS_UI_ProcedimentosTest(SetUpTearDown fixture)
        {
            _page = fixture.Page;
            TestReporting.Begin(fixture);
        }

        [Trait("TestCaseId", "CP-PRO-01")]
        [RetryFact(2)]
        public async Task TF_01_PreencherExemploECadastrarProcedimentoTussValido()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "4. Procedimentos TUSS");

                await ActionsHelper.ClicarAsync(ButtonPreencherExemploProcedimento(_page));
                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Exemplo de Procedimento TUSS preenchido!");

                var tussUnico = MassaDadosClinica.GerarCodigoTussUnico();
                await ActionsHelper.PreencherAsync(InputCodigoTuss(_page), tussUnico);
                await ActionsHelper.PreencherAsync(InputDescricaoProcedimento(_page), "Ressonância Magnética Cardíaca QAStudioCP");
                await ActionsHelper.PreencherAsync(InputValorReferencia(_page), "640");
                await ActionsHelper.ClicarAsync(ButtonCadastrarProcedimento(_page));

                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), $"Procedimento TUSS {tussUnico}");
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "cadastrado com sucesso!");
                await ActionsHelper.ValidarTextoAsync(ElementTabelaProcedimentos(_page), tussUnico);
                await ActionsHelper.ValidarTextoAsync(ElementTabelaProcedimentos(_page), "7 dias úteis");
                await ActionsHelper.ValidarTextoAsync(ElementTabelaProcedimentos(_page), "30 dias corridos");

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

        [Trait("TestCaseId", "CP-PRO-02")]
        [RetryFact(2)]
        public async Task TF_02_ValidarMensagensNegativasCamposObrigatoriosEValorNegativoTuss()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "4. Procedimentos TUSS");

                // 1. Código TUSS e Descrição vazios
                await ActionsHelper.PreencherAsync(InputCodigoTuss(_page), "");
                await ActionsHelper.PreencherAsync(InputDescricaoProcedimento(_page), "");
                await ActionsHelper.ClicarAsync(ButtonCadastrarProcedimento(_page));

                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Informe o Código TUSS e a Descrição do Procedimento");

                // 2. Valor de referência negativo -> rejeitado pela regra de domínio da API
                await ActionsHelper.PreencherAsync(InputCodigoTuss(_page), MassaDadosClinica.GerarCodigoTussUnico());
                await ActionsHelper.PreencherAsync(InputDescricaoProcedimento(_page), "Procedimento Valor Negativo QA");
                await ActionsHelper.PreencherAsync(InputValorReferencia(_page), "-50");
                await ActionsHelper.ClicarAsync(ButtonCadastrarProcedimento(_page));

                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Valor de referência da tabela interna deve ser maior que zero.");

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
