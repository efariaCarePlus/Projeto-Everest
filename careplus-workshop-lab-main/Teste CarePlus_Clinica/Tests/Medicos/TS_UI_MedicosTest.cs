using System;
using System.Threading.Tasks;
using CarePlusClinica.Scr.Data;
using CarePlusClinica.Scr.Helpers;
using CarePlusClinica.Scr.Pages;
using static CarePlusClinica.Scr.Pages.MedicosPage;
using CarePlusClinica.TestesFuncionais.Support;
using Microsoft.Playwright;
using Xunit;
using xRetry;

namespace CarePlusClinica.TestesFuncionais.Medicos
{
    [Collection("PlaywrightCollection")]
    public class TS_UI_MedicosTest
    {
        private readonly IPage _page;

        public TS_UI_MedicosTest(SetUpTearDown fixture)
        {
            _page = fixture.Page;
            TestReporting.Begin(fixture);
        }

        [Trait("TestCaseId", "CP-MED-01")]
        [RetryFact(2)]
        public async Task TF_01_CadastrarFiltrarEditarEExcluirMedicoComRating()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "3. Médicos");

                var cpfUnico = MassaDadosClinica.GerarCpfValidoUnico();
                var crmUnico = MassaDadosClinica.GerarCrmUnico();
                var nomeMedico = "Dra. Beatriz QAStudioCP";

                await ActionsHelper.PreencherAsync(InputNomeMedico(_page), nomeMedico);
                await ActionsHelper.PreencherAsync(InputCrm(_page), crmUnico);
                await ActionsHelper.PreencherAsync(InputCpf(_page), cpfUnico);
                await ActionsHelper.PreencherAsync(InputUfCrm(_page), "RJ");
                await ActionsHelper.PreencherAsync(InputEspecialidade(_page), "Dermatologia Clínica");
                await ActionsHelper.SelecionarOpcaoAsync(SelectRating(_page), "★★★★☆ (4 Estrelas — Muito Bom)");
                await ActionsHelper.MarcarAsync(CheckBoxCredenciadoRede(_page));
                await ActionsHelper.ClicarAsync(ButtonSalvarMedico(_page));

                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "cadastrado com sucesso!");
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "★★★★☆");

                // Filtrar médico pelo CRM
                await ActionsHelper.PreencherAsync(InputBuscarMedico(_page), crmUnico);
                await ActionsHelper.ValidarTextoAsync(ElementContadorFiltro(_page), "Exibindo 1 de");
                await ActionsHelper.ValidarTextoAsync(ElementTabelaMedicos(_page), nomeMedico);
                await ActionsHelper.ValidarTextoAsync(ElementTabelaMedicos(_page), "(4/5)");

                var linhaMedico = ElementTabelaMedicos(_page).Locator("tbody tr").First;

                // Editar médico para 5 estrelas
                await ActionsHelper.ClicarAsync(linhaMedico.GetByRole(AriaRole.Button, new() { Name = "✏️ Editar" }));
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "Editando o Médico #");

                await ActionsHelper.SelecionarOpcaoAsync(SelectRating(_page), "★★★★★ (5 Estrelas — Excelência)");
                await ActionsHelper.PreencherAsync(InputEspecialidade(_page), "Dermatologia Cirúrgica");
                await ActionsHelper.ClicarAsync(ButtonSalvarMedico(_page));

                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "atualizado com sucesso!");
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "★★★★★");
                await ActionsHelper.ValidarTextoAsync(ElementTabelaMedicos(_page), "Dermatologia Cirúrgica");

                // Excluir médico (confirm() tratado automaticamente pela fixture)
                await ActionsHelper.ClicarAsync(linhaMedico.GetByRole(AriaRole.Button, new() { Name = "🗑️ Excluir" }));
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "excluído com sucesso!");
                await ActionsHelper.PreencherAsync(InputBuscarMedico(_page), "");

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

        [Trait("TestCaseId", "CP-MED-02")]
        [RetryFact(2)]
        public async Task TF_02_ValidarPreenchimentoAutomaticoExemploMedicoEMensagem()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "3. Médicos");

                await ActionsHelper.ClicarAsync(ButtonPreencherExemploMedico(_page));
                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Exemplo de médico preenchido com CPF válido/único e Rating 5 estrelas!");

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

        [Trait("TestCaseId", "CP-MED-03")]
        [RetryFact(2)]
        public async Task TF_03_ValidarMensagensNegativasCamposObrigatoriosECpfInvalidoMedico()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "3. Médicos");

                // 1. Campos obrigatórios em branco
                await ActionsHelper.PreencherAsync(InputNomeMedico(_page), "");
                await ActionsHelper.PreencherAsync(InputCrm(_page), "");
                await ActionsHelper.PreencherAsync(InputEspecialidade(_page), "");
                await ActionsHelper.ClicarAsync(ButtonSalvarMedico(_page));

                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Informe o Nome do Médico, CRM e Especialidade");

                // 2. CPF com dígitos repetidos (inválido)
                await ActionsHelper.PreencherAsync(InputNomeMedico(_page), "Dr. Teste CPF Invalido");
                await ActionsHelper.PreencherAsync(InputCrm(_page), MassaDadosClinica.GerarCrmUnico());
                await ActionsHelper.PreencherAsync(InputEspecialidade(_page), "Ortopedia");
                await ActionsHelper.PreencherAsync(InputCpf(_page), "999.999.999-99");
                await ActionsHelper.ClicarAsync(ButtonSalvarMedico(_page));

                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "CPF do médico inválido: informe os 11 dígitos numéricos");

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

        [Trait("TestCaseId", "CP-MED-04")]
        [RetryFact(2)]
        public async Task TF_04_ValidarMensagensNegativasCpfDuplicadoECrmDuplicadoMedico()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "3. Médicos");

                // 1. CPF já existente (médico #1 -> 234.567.890-12)
                await ActionsHelper.PreencherAsync(InputNomeMedico(_page), "Dr. Duplicidade CPF");
                await ActionsHelper.PreencherAsync(InputCrm(_page), MassaDadosClinica.GerarCrmUnico());
                await ActionsHelper.PreencherAsync(InputUfCrm(_page), "SP");
                await ActionsHelper.PreencherAsync(InputEspecialidade(_page), "Neurologia");
                await ActionsHelper.PreencherAsync(InputCpf(_page), "234.567.890-12");
                await ActionsHelper.ClicarAsync(ButtonSalvarMedico(_page));

                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "CPF duplicado: já pertence ao médico #1");
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "Regra AB#33: O CPF do médico deve ser único!");

                // 2. CPF inédito, porém CRM/UF já existente (145890 / SP) -> rejeição da API
                await ActionsHelper.PreencherAsync(InputCpf(_page), MassaDadosClinica.GerarCpfValidoUnico());
                await ActionsHelper.PreencherAsync(InputCrm(_page), "145890");
                await ActionsHelper.PreencherAsync(InputUfCrm(_page), "SP");
                await ActionsHelper.ClicarAsync(ButtonSalvarMedico(_page));

                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Já existe um médico cadastrado com CRM '145890/SP'.");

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
