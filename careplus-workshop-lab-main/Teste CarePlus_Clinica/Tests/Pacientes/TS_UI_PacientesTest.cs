using System;
using System.Threading.Tasks;
using CarePlusClinica.Scr.Data;
using CarePlusClinica.Scr.Helpers;
using CarePlusClinica.Scr.Pages;
using static CarePlusClinica.Scr.Pages.PacientesPage;
using CarePlusClinica.TestesFuncionais.Support;
using Microsoft.Playwright;
using Xunit;
using xRetry;

namespace CarePlusClinica.TestesFuncionais.Pacientes
{
    [Collection("PlaywrightCollection")]
    public class TS_UI_PacientesTest
    {
        private readonly IPage _page;

        public TS_UI_PacientesTest(SetUpTearDown fixture)
        {
            _page = fixture.Page;
            TestReporting.Begin(fixture);
        }

        [Trait("TestCaseId", "CP-PAC-01")]
        [RetryFact(2)]
        public async Task TF_01_CadastrarFiltrarEditarEExcluirPacienteValido()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "2. Pacientes");

                var cpfUnico = MassaDadosClinica.GerarCpfValidoUnico();
                var carteirinhaUnica = MassaDadosClinica.GerarCarteirinhaUnica();
                var nomePaciente = "Paciente Automacao QAStudioCP";

                await ActionsHelper.PreencherAsync(InputNomeCompleto(_page), nomePaciente);
                await ActionsHelper.PreencherAsync(InputCarteirinha(_page), carteirinhaUnica);
                await ActionsHelper.PreencherAsync(InputCpf(_page), cpfUnico);
                await ActionsHelper.SelecionarOpcaoAsync(SelectPlanoAns(_page), "489012231");
                await ActionsHelper.PreencherAsync(InputDescricao(_page), "Checkup Preventivo Inicial QA");
                await ActionsHelper.ClicarAsync(ButtonSalvarPaciente(_page));

                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "salvo com sucesso! Hash LGPD:");
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), cpfUnico);

                await ActionsHelper.PreencherAsync(InputBuscarPaciente(_page), cpfUnico);
                await ActionsHelper.ValidarTextoAsync(ElementContadorFiltro(_page), "Exibindo 1 de");
                await ActionsHelper.ValidarTextoAsync(ElementTabelaPacientes(_page), nomePaciente);
                await ActionsHelper.ValidarTextoAsync(ElementTabelaPacientes(_page), carteirinhaUnica);

                var linhaPaciente = ElementTabelaPacientes(_page).Locator("tbody tr").First;

                await ActionsHelper.ClicarAsync(linhaPaciente.GetByRole(AriaRole.Button, new() { Name = "✏️ Editar" }));
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "Editando o Paciente #");

                await ActionsHelper.SelecionarOpcaoAsync(SelectPlanoAns(_page), "489012232");
                await ActionsHelper.PreencherAsync(InputDescricao(_page), "Checkup Preventivo Editado QA");
                await ActionsHelper.ClicarAsync(ButtonSalvarPaciente(_page));

                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "atualizado com sucesso!");
                await ActionsHelper.ValidarTextoAsync(ElementTabelaPacientes(_page), "Checkup Preventivo Editado QA");

                await ActionsHelper.ClicarAsync(linhaPaciente.GetByRole(AriaRole.Button, new() { Name = "🗑️ Excluir" }));
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "excluído com sucesso!");
                await ActionsHelper.PreencherAsync(InputBuscarPaciente(_page), "");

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

        [Trait("TestCaseId", "CP-PAC-02")]
        [RetryFact(2)]
        public async Task TF_02_ValidarMensagensNegativasNomeObrigatorioECpfInvalido()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "2. Pacientes");

                await ActionsHelper.PreencherAsync(InputNomeCompleto(_page), "");
                await ActionsHelper.ClicarAsync(ButtonSalvarPaciente(_page));
                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Informe o Nome Completo do Beneficiário");

                await ActionsHelper.PreencherAsync(InputNomeCompleto(_page), "Beneficiario CPF Repetido");
                await ActionsHelper.PreencherAsync(InputCpf(_page), "111.111.111-11");
                await ActionsHelper.ClicarAsync(ButtonSalvarPaciente(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Informe um CPF válido com 11 dígitos numéricos");

                await ActionsHelper.PreencherAsync(InputCpf(_page), "123.45");
                await ActionsHelper.ClicarAsync(ButtonSalvarPaciente(_page));
                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    "Informe um CPF válido com 11 dígitos numéricos");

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

        [Trait("TestCaseId", "CP-PAC-03")]
        [RetryFact(2)]
        public async Task TF_03_ValidarMensagensNegativasCpfDuplicadoECarteirinhaDuplicada()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "2. Pacientes");

                // Cadastra registro base autocontido para garantir CPF e Carteirinha conhecidos
                var cpfBase = MassaDadosClinica.GerarCpfValidoUnico();
                var carteirinhaBase = MassaDadosClinica.GerarCarteirinhaUnica();

                await ActionsHelper.PreencherAsync(InputNomeCompleto(_page), "Beneficiario Base Unicidade QA");
                await ActionsHelper.PreencherAsync(InputCarteirinha(_page), carteirinhaBase);
                await ActionsHelper.PreencherAsync(InputCpf(_page), cpfBase);
                await ActionsHelper.ClicarAsync(ButtonSalvarPaciente(_page));
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "salvo com sucesso!");

                // 1. Tentar duplicar o mesmo CPF com outra carteirinha
                await ActionsHelper.PreencherAsync(InputNomeCompleto(_page), "Beneficiario Duplicado CPF");
                await ActionsHelper.PreencherAsync(InputCarteirinha(_page), MassaDadosClinica.GerarCarteirinhaUnica());
                await ActionsHelper.PreencherAsync(InputCpf(_page), cpfBase);
                await ActionsHelper.ClicarAsync(ButtonSalvarPaciente(_page));

                await ActionsHelper.ValidarVisivelAsync(ElementAlertaFeedback(_page));
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "CPF Duplicado!");
                await ActionsHelper.ValidarTextoAsync(ElementAlertaFeedback(_page), "Regra AB#31: O CPF deve ser único (não pode repetir)!");

                // 2. Tentar duplicar a mesma Carteirinha com CPF inédito -> rejeição da API
                await ActionsHelper.PreencherAsync(InputCpf(_page), MassaDadosClinica.GerarCpfValidoUnico());
                await ActionsHelper.PreencherAsync(InputCarteirinha(_page), carteirinhaBase);
                await ActionsHelper.ClicarAsync(ButtonSalvarPaciente(_page));

                await ActionsHelper.ValidarTextoAsync(
                    ElementAlertaFeedback(_page),
                    $"Já existe um paciente cadastrado com a carteirinha '{carteirinhaBase}'.");

                // Limpeza do registro base
                await ActionsHelper.PreencherAsync(InputBuscarPaciente(_page), cpfBase);
                var linhaBase = ElementTabelaPacientes(_page).Locator("tbody tr").First;
                await ActionsHelper.ClicarAsync(linhaBase.GetByRole(AriaRole.Button, new() { Name = "🗑️ Excluir" }));
                await ActionsHelper.PreencherAsync(InputBuscarPaciente(_page), "");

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

        [Trait("TestCaseId", "CP-PAC-04")]
        [RetryFact(2)]
        public async Task TF_04_ValidarMensagemBuscaPacienteSemResultados()
        {
            var success = false;
            Exception? capturedEx = null;
            try
            {
                await NavegacaoPortalHelper.SelecionarAbaAsync(_page, "2. Pacientes");

                await ActionsHelper.PreencherAsync(InputBuscarPaciente(_page), "PACIENTE_INEXISTENTE_QA_999");
                await ActionsHelper.ValidarTextoAsync(ElementTabelaPacientes(_page), "Nenhum paciente encontrado para o filtro");
                await ActionsHelper.ValidarTextoAsync(ElementTabelaPacientes(_page), "PACIENTE_INEXISTENTE_QA_999");

                await ActionsHelper.ClicarAsync(ButtonLimparBusca(_page));
                await ActionsHelper.ValidarValorAsync(InputBuscarPaciente(_page), "");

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
