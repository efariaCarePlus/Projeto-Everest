# Technical Design: Suíte de Testes Automatizados CarePlus Clínica no padrão V2_QAStudioCP

-   **Change ID:** `qa-studio-careplus-clinica`
-   **Track:** `standard`
-   **ADR:** `N/A`

## 1. Skills, References & Knowledge Catalog Standards Applied

### 1.1 Enterprise Knowledge Catalog Standards (`Tier 0A` — via `sdd-knowledge-catalog` MCP)

Rule ID | Knowledge Catalog Entry URI | Pillar / Domain | Trust Tier | Concrete Invariant Applied
:------ | :-------------------------- | :-------------- | :--------- | :-------------------------
`none`  | `N/A`                       | `N/A`           | `N/A`      | `Knowledge Catalog disabled by default (.sdd/state.yaml)`

### 1.2 Companion Skills & Local References (`Tier 0B` - `Tier 3`)

Skill / Reference Path | Tier | Concrete Rule / Pattern Applied
:--------------------- | :--- | :------------------------------
`tdd-and-debugging.md` | Core | Fluxo estrito `RED -> GREEN -> REFACTOR -> Scoped VERIFY`, falha rápida para entradas inválidas, zero simulações artificiais em Page Objects e verificação real contra `http://localhost:5000`.

## 2. Architecture & Data Flow

```mermaid
flowchart LR
    Runner["xUnit + xRetry Runner (dotnet test)"] --> Fixture["PlaywrightCollection / SetUpTearDown"]
    Fixture --> Browser["Playwright Browser (Edge / Chrome / Chromium)"]
    Suites["Suites TS_UI_*Test (TF_01..TF_n)"] --> Helpers["ActionsHelper & VarGlobalHelper & NavegacaoPortalHelper"]
    Suites --> Pages["Static POMs (Scr/Pages/*Page.cs)"]
    Helpers --> Browser
    Pages --> Browser
    Browser --> App["CarePlus.Clinica App (http://localhost:5000)"]
    Suites --> Reporting["TestReporting (HTML / Screenshots / Videos)"]
```

-   **Aderência Integral ao `V2_QAStudioCP`:** A pasta `careplus-workshop-lab-main/Teste CarePlus_Clinica` replica exatamente o contrato estrutural do `ProjectEndpoints.cs` (`Scr/Config`, `Scr/Core`, `Scr/Core/TestReporting`, `Scr/Helpers`, `Scr/Data`, `Scr/Pages`, `Tests`, `.csproj`, `.sln`, `.env` e `.env.template`), permitindo abertura imediata no **QA Studio CP** (`/api/project/open` e `/api/project/structure`). [^src-01]
-   **Ciclo Compartilhado `PlaywrightCollection` (`DisableParallelization = true`):** `SetUpTearDown` gerencia uma instância única de navegador por execução de coleção, respeitando `HEADLESS=true` em automação/CI e `Channel = "msedge"` (com fallback automático para `"chrome"` e Chromium padrão caso Edge não esteja disponível), navegando inicialmente para `ConfigLoader.BaseURL` (`http://localhost:5000`). [^src-01]
-   **Padrão Estático POM + `ActionsHelper`:** Cada módulo da aplicação possui uma `public static class <Modulo>Page` contendo exclusivamente métodos estáticos `public static ILocator <Prefixo><Elemento>(IPage page)` sob `// Locators`, enquanto os testes `TF_XX_*` em `TS_UI_<Modulo>Test` utilizam `using static CarePlusClinica.Scr.Pages.<Modulo>Page;` e executam cliques, preenchimentos, seleções e validações por meio de `ActionsHelper`. [^src-01] [^src-02]
-   **Isolamento de Massa Dinâmica:** `MassaDadosClinica.cs` em `Scr/Data/` gera CPFs únicos de 11 dígitos não colidentes e carteirinhas no formato `CP-XXXXXX-XX` a cada execução, garantindo idempotência contra o repositório em memória de `CarePlus.Clinica` sem alterar o código da aplicação alvo. [^src-02]

## 3. File Map

File Path | Action | Responsibility
:-------- | :----- | :-------------
`careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln` | `create` | Solution Visual Studio da suíte de automação |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.csproj` | `create` | Projeto `.NET 8` com `Microsoft.Playwright`, `xunit`, `xunit.runner.visualstudio`, `xRetry`, `coverlet.collector` |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/.env` | `create` | Variáveis locais (`BASE_URL=http://localhost:5000`, `PROJECT_LANGUAGE=pt-BR`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/.env.template` | `create` | Template versionável de variáveis de ambiente |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/.gitignore` | `create` | Ignora `bin/`, `obj/`, `TestReport/`, `ArquivoUpLoads/` e `.env` local |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Config/ConfigLoader.cs` | `create` | Resolução de `BaseURL` e credenciais via ambiente / `.env` (`namespace CarePlusClinica.Core`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Core/Fixture.cs` | `create` | Definição de `[CollectionDefinition("PlaywrightCollection", DisableParallelization = true)]` |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Core/SetupTearDown.cs` | `create` | `IAsyncLifetime` do Playwright com fallback `msedge -> chrome -> chromium`, viewport, timeouts e vídeo |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Core/TestReporting/TestReporting.cs` | `create` | Relatório HTML regressivo paginado (`<= 61 MB`), screenshots e associação de vídeos `.webm` por suíte |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Helpers/ActionsHelper.cs` | `create` | Wrappers corporativos (`ClicarAsync`, `PreencherAsync`, `SelecionarOpcaoAsync`, `MarcarAsync`, `ValidarVisivelAsync`, `ValidarTextoAsync`, etc.) com fallback contra interceptação de ponteiro |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Helpers/VarGlobalHelper.cs` | `create` | Dicionário concorrente de variáveis globais e dinâmicas de sessão |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Helpers/NavegacaoPortalHelper.cs` | `create` | Helper reutilizável para abertura garantida do portal em `ConfigLoader.BaseURL` e troca segura entre as 6 abas |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Data/MassaDadosClinica.cs` | `create` | Gerador determinístico/único de CPFs de 11 dígitos, carteirinhas `CP-XXXXXX-XX`, CRMs e códigos TUSS de teste |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/Smoke/TS_UI_InfraestruturaBaseTest.cs` | `create` | Smoke test validando `ConfigLoader`, carregamento do cabeçalho principal e navegação das 6 abas (`AC1`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/AtendimentosPage.cs` | `create` | Locators estáticos da Aba 1 (`Atendimentos & Reembolso`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/Atendimentos/TS_UI_AtendimentosTest.cs` | `create` | Testes `TF_01..TF_03` de simulação de prévia Livre Escolha, registro de atendimento e Rede Referenciada (`AC2`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/PacientesPage.cs` | `create` | Locators estáticos da Aba 2 (`Pacientes`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/Pacientes/TS_UI_PacientesTest.cs` | `create` | Testes `TF_01..TF_04` de cadastro, busca, edição, validação de CPF/carteirinha inválidos/duplicados e exclusão (`AC3`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/MedicosPage.cs` | `create` | Locators estáticos da Aba 3 (`Médicos`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/Medicos/TS_UI_MedicosTest.cs` | `create` | Testes `TF_01..TF_04` de cadastro com CPF único + rating `1..5`, busca, edição, CPF duplicado e exclusão (`AC4`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/ProcedimentosPage.cs` | `create` | Locators estáticos da Aba 4 (`Procedimentos TUSS`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/Procedimentos/TS_UI_ProcedimentosTest.cs` | `create` | Testes `TF_01..TF_03` de cadastro TUSS válido, prazos RN 566 e bloqueio de código vazio / valor `<= 0` (`AC5`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/CommandCenterSdlcPage.cs` | `create` | Locators estáticos da Aba 5 (`Command Center SDLC IA`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/CommandCenterSdlc/TS_UI_CommandCenterSdlcTest.cs` | `create` | Testes `TF_01..TF_03` de banner `DEMONSTRAÇÃO`, filtros de fluxos e alternância das 6 sub-visões (`AC6`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/ContainersAgentesPage.cs` | `create` | Locators estáticos da Aba 6 (`Containers GKE & gVisor`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/ContainersAgentes/TS_UI_ContainersAgentesTest.cs` | `create` | Testes `TF_01..TF_02` de containers persistentes, cards dos 7 agentes `gVisor` e inspetor `kubectl logs` + YAML (`AC7`) |
`careplus-workshop-lab-main/Teste CarePlus_Clinica/README.md` | `create` | Guia de execução local/headless, abertura no `V2_QAStudioCP` e geração de relatórios (`AC8`) |

## 4. Interfaces, Contracts & Error Model

```csharp
namespace CarePlusClinica.Core
{
    public static class ConfigLoader
    {
        public static string BaseURL { get; } // Lê BASE_URL do ambiente/.env com fallback "http://localhost:5000"
    }
}

namespace CarePlusClinica.Scr.Pages
{
    public static class PacientesPage
    {
        // Locators
        public static ILocator ButtonAbaPacientes(IPage page) => ...;
        public static ILocator InputNomeCompleto(IPage page) => page.Locator("#pac-nome");
        public static ILocator InputCarteirinha(IPage page) => page.Locator("#pac-carteirinha");
        public static ILocator InputCpf(IPage page) => page.Locator("#pac-cpf");
        public static ILocator SelectPlanoAns(IPage page) => page.Locator("#pac-plano");
        public static ILocator InputDescricao(IPage page) => page.Locator("#pac-descricao");
        public static ILocator CheckBoxCarencia(IPage page) => page.Locator("#pac-carencia");
        public static ILocator ButtonSalvarPaciente(IPage page) => ...;
        public static ILocator InputBuscarPaciente(IPage page) => page.Locator("#pac-busca-input");
    }
}

namespace CarePlusClinica.TestesFuncionais.Pacientes
{
    [Collection("PlaywrightCollection")]
    public class TS_UI_PacientesTest
    {
        public TS_UI_PacientesTest(SetUpTearDown fixture);
        [Trait("TestCaseId", "CP-PAC-01")]
        [RetryFact(2)]
        public async Task TF_01_CadastrarFiltrarEditarExcluirPacienteValido();
    }
}
```

-   **Modelo de Erros Validado:**
    -   Carteirinha fora de `^CP-\d{6}-\d{2}$` -> alerta visual vermelho contendo `"Formato de carteirinha inválido"`.
    -   CPF inválido (`!= 11` dígitos ou dígitos repetidos) -> alerta visual contendo `"CPF"` e `"11 dígitos"`.
    -   CPF duplicado (Paciente ou Médico) -> alerta visual contendo `"CPF duplicado"`.
    -   Procedimento TUSS sem código ou `valorReferenciaTabelaInterna <= 0` -> alerta visual contendo `"Código TUSS é obrigatório"` ou `"maior que zero"`.

## 5. Reliability, Security & Observability

-   **Reliability & Resilience:** Timeouts padrão de `30s` para navegação e asserções Playwright (`Expect`), atributo `[RetryFact(2)]` do `xRetry`, fallback automático de canal de navegador (`msedge` -> `chrome` -> Chromium padrão) em `SetUpTearDown` e clique resiliente no `ActionsHelper.ClicarAsync` (clique nativo Playwright com fallback JS `el => el.click()` caso haja interceptação de ponteiro). [^src-01]
-   **Security & Privacy:** Execução 100% local contra `http://localhost:5000`; dados exclusivamente sintéticos gerados por `MassaDadosClinica` (zero CPFs/dados pessoais reais); `.env` sem segredos reais.
-   **Observability:** `TestReporting` registra tempo em milissegundos, URL testada, stack trace em caso de falha, screenshots passo a passo (`TestReport/screenshots/<TF_Name>/step_XX.png`) e vídeos `.webm` em modo visual (`HEADLESS=false`), consolidando relatório HTML paginado. [^src-01]

## 6. Legacy Parity & Spec Delta

-   **Target Spec(s) to Promote at Close:** `.sdd/specs/qa-studio-careplus-clinica.md`

## 7. Traceability Matrix (`AC -> File -> Test`)

AC | Target File(s) | Automated Test
:- | :------------- | :-------------
`AC1` | `TesteCarePlus_Clinica.csproj`, `Scr/Config/ConfigLoader.cs`, `Scr/Core/*`, `Scr/Helpers/*`, `Scr/Data/MassaDadosClinica.cs` | `TS_UI_InfraestruturaBaseTest.TF_01_ValidarCarregamentoPortalENavegacaoSeisAbas`
`AC2` | `Scr/Pages/AtendimentosPage.cs`, `Tests/Atendimentos/TS_UI_AtendimentosTest.cs` | `TS_UI_AtendimentosTest.TF_01..TF_03`
`AC3` | `Scr/Pages/PacientesPage.cs`, `Tests/Pacientes/TS_UI_PacientesTest.cs` | `TS_UI_PacientesTest.TF_01..TF_03`
`AC4` | `Scr/Pages/MedicosPage.cs`, `Tests/Medicos/TS_UI_MedicosTest.cs` | `TS_UI_MedicosTest.TF_01..TF_03`
`AC5` | `Scr/Pages/ProcedimentosPage.cs`, `Tests/Procedimentos/TS_UI_ProcedimentosTest.cs` | `TS_UI_ProcedimentosTest.TF_01..TF_02`
`AC6` | `Scr/Pages/CommandCenterSdlcPage.cs`, `Tests/CommandCenterSdlc/TS_UI_CommandCenterSdlcTest.cs` | `TS_UI_CommandCenterSdlcTest.TF_01..TF_02`
`AC7` | `Scr/Pages/ContainersAgentesPage.cs`, `Tests/ContainersAgentes/TS_UI_ContainersAgentesTest.cs` | `TS_UI_ContainersAgentesTest.TF_01..TF_02`
`AC8` | `careplus-workshop-lab-main/Teste CarePlus_Clinica/README.md`, `TesteCarePlus_Clinica.sln` | Execução completa `dotnet test -e HEADLESS=true "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln"` (20 testes `TF_*` aprovados)

<!-- disableFinding(LINK_RELATIVE_G3DOC) -->

## Sources

[^src-01]: [`Padrao Corporativo V2_QAStudioCP`](../../sources/standards/v2-qastudiocp-padrao.md)
[^src-02]: [`Aplicacao CarePlus Clinica`](../../sources/domain/careplus-clinica-app.md)

