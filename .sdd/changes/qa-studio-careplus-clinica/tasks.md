# Implementation Tasks (DAG): Suíte de Testes Automatizados CarePlus Clínica no padrão V2_QAStudioCP

Execute via the **Topological Wave Scheduler** in `references/phase-build.md`.

## 1. Execution Graph (DAG) & Wave Schedule

```mermaid
flowchart TD
    subgraph W1["Wave 1: Infraestrutura Base V2_QAStudioCP"]
        T1["T1: Base Core, Helpers, Data e Smoke Test"]
    end
    subgraph W2["Wave 2: Page Objects e Suites por Modulo"]
        T2["T2: Aba 1 Atendimentos e Previa"]
        T3["T3: Aba 2 CRUD e Validacoes de Pacientes"]
        T4["T4: Aba 3 CRUD, CPF Unico e Rating de Medicos"]
        T5["T5: Aba 4 Catalogo e Validacoes TUSS"]
        T6["T6: Aba 5 Command Center SDLC IA"]
        T7["T7: Aba 6 Containers GKE e gVisor"]
    end
    subgraph W3["Wave 3: Documentacao e Regressivo Completo"]
        T8["T8: Guia Operacional e Suite Regressiva Completa"]
    end
    T1 --> T2
    T1 --> T3
    T1 --> T4
    T1 --> T5
    T1 --> T6
    T1 --> T7
    T2 --> T8
    T3 --> T8
    T4 --> T8
    T5 --> T8
    T6 --> T8
    T7 --> T8
```

Wave | Parallelizable Nodes | Prerequisite Nodes (`Depends on`) | Wave Barrier Verification
:--- | :------------------- | :-------------------------------- | :------------------------
**Wave 1 (Foundation)** | `T1` | `none` | `dotnet test "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln" --filter "FullyQualifiedName~TS_UI_InfraestruturaBaseTest"`
**Wave 2 (Parallel Suites)** | `T2`, `T3`, `T4`, `T5`, `T6`, `T7` | `T1` | `dotnet test "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln"`
**Wave 3 (Regression & Docs)** | `T8` | `T2`, `T3`, `T4`, `T5`, `T6`, `T7` | `dotnet test "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln"` e `dotnet test careplus-workshop-lab-main/careplus-workshop-lab-main/careplus-clinica-app/CarePlus.Clinica.sln`

## 2. Task Nodes

### Wave 1 - Infraestrutura Base V2_QAStudioCP

-   [x] **T1: Criar infraestrutura base compatível com `V2_QAStudioCP` e Smoke Test**

    -   **Depends on:** `none`
    -   **AC:** `AC1`
    -   **Files:** `careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.csproj`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/.env`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/.env.template`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Config/ConfigLoader.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Core/Fixture.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Core/SetupTearDown.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Core/TestReporting/TestReporting.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Helpers/ActionsHelper.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Helpers/VarGlobalHelper.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Helpers/NavegacaoPortalHelper.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Data/MassaDadosClinica.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/Smoke/TS_UI_InfraestruturaBaseTest.cs`
    -   **Sources:** `[^src-01]`, `[^src-02]`
    -   **Standards:** `none`
    -   **Skills:** `tdd-and-debugging.md`
    -   **RED:** Criar `TS_UI_InfraestruturaBaseTest` validando `ConfigLoader.BaseURL`, título principal do portal e navegação pelas 6 abas antes da implementação completa dos helpers.
    -   **GREEN:** Implementar `ConfigLoader`, `Fixture`, `SetupTearDown` (`msedge` -> `chrome` -> Chromium), `TestReporting`, `ActionsHelper`, `VarGlobalHelper`, `NavegacaoPortalHelper` e `MassaDadosClinica`.
    -   **REFACTOR:** Garantir leitura de `.env` resiliente em qualquer diretório de trabalho e limpeza sem warnings de compilação.
    -   **VERIFY:** `dotnet test "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln" --filter "FullyQualifiedName~TS_UI_InfraestruturaBaseTest"`

### Wave 2 - Page Objects e Suítes Funcionais por Módulo

-   [ ] **T2: Implementar `AtendimentosPage` e `TS_UI_AtendimentosTest` (Aba 1)**

    -   **Depends on:** `T1`
    -   **AC:** `AC2`
    -   **Files:** `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/AtendimentosPage.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/Atendimentos/TS_UI_AtendimentosTest.cs`
    -   **Sources:** `[^src-01]`, `[^src-02]`
    -   **Standards:** `none`
    -   **Skills:** `tdd-and-debugging.md`
    -   **RED:** Escrever `TF_01_SimularPreviaLivreEscolhaSemPersistir`, `TF_02_RegistrarAtendimentoLivreEscolhaComSucesso` e `TF_03_RegistrarAtendimentoRedeReferenciadaReembolsoZero` em `TS_UI_AtendimentosTest.cs`.
    -   **GREEN:** Implementar todos os locators estáticos semânticos em `AtendimentosPage.cs` para selects, valor do recibo, botões de ação, banner de prévia e grade de atendimentos.
    -   **REFACTOR:** Padronizar nomes `Select*`, `Input*`, `Button*`, `Element*` conforme convenção `V2_QAStudioCP`.
    -   **VERIFY:** `dotnet test "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln" --filter "FullyQualifiedName~TS_UI_AtendimentosTest"`

-   [ ] **T3: Implementar `PacientesPage` e `TS_UI_PacientesTest` (Aba 2)**

    -   **Depends on:** `T1`
    -   **AC:** `AC3`
    -   **Files:** `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/PacientesPage.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/Pacientes/TS_UI_PacientesTest.cs`
    -   **Sources:** `[^src-01]`, `[^src-02]`
    -   **Standards:** `none`
    -   **Skills:** `tdd-and-debugging.md`
    -   **RED:** Escrever `TF_01_CadastrarFiltrarEditarExcluirPacienteValido`, `TF_02_ValidarBloqueioCarteirinhaInvalida` e `TF_03_ValidarBloqueioCpfInvalidoEDuplicado` em `TS_UI_PacientesTest.cs`.
    -   **GREEN:** Implementar `PacientesPage.cs` mapeando `#pac-nome`, `#pac-carteirinha`, `#pac-cpf`, `#pac-plano`, `#pac-descricao`, `#pac-carencia`, `#pac-busca-input`, alertas e ações da linha filtrada.
    -   **REFACTOR:** Garantir limpeza do paciente criado ao final do teste para não poluir massa compartilhada.
    -   **VERIFY:** `dotnet test "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln" --filter "FullyQualifiedName~TS_UI_PacientesTest"`

-   [ ] **T4: Implementar `MedicosPage` e `TS_UI_MedicosTest` (Aba 3)**

    -   **Depends on:** `T1`
    -   **AC:** `AC4`
    -   **Files:** `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/MedicosPage.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/Medicos/TS_UI_MedicosTest.cs`
    -   **Sources:** `[^src-01]`, `[^src-02]`
    -   **Standards:** `none`
    -   **Skills:** `tdd-and-debugging.md`
    -   **RED:** Escrever `TF_01_CadastrarFiltrarEditarExcluirMedicoComRating`, `TF_02_ValidarPreenchimentoAutomaticoMedicoExemplo` e `TF_03_ValidarBloqueioCpfDuplicadoMedico` em `TS_UI_MedicosTest.cs`.
    -   **GREEN:** Implementar `MedicosPage.cs` mapeando `#med-nome`, `#med-crm`, `#med-cpf`, `#med-uf`, `#med-esp`, `#med-rating`, `#med-cred`, `#med-busca-input`, alertas e botões de edição/exclusão.
    -   **REFACTOR:** Isolar seletores de linha por CRM/CPF único gerado via `MassaDadosClinica`.
    -   **VERIFY:** `dotnet test "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln" --filter "FullyQualifiedName~TS_UI_MedicosTest"`

-   [ ] **T5: Implementar `ProcedimentosPage` e `TS_UI_ProcedimentosTest` (Aba 4)**

    -   **Depends on:** `T1`
    -   **AC:** `AC5`
    -   **Files:** `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/ProcedimentosPage.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/Procedimentos/TS_UI_ProcedimentosTest.cs`
    -   **Sources:** `[^src-01]`, `[^src-02]`
    -   **Standards:** `none`
    -   **Skills:** `tdd-and-debugging.md`
    -   **RED:** Escrever `TF_01_CadastrarProcedimentoTussValidoEVerificarPrazosRn566` e `TF_02_ValidarBloqueioProcedimentoSemCodigoOuValorInvalido` em `TS_UI_ProcedimentosTest.cs`.
    -   **GREEN:** Implementar `ProcedimentosPage.cs` mapeando inputs de Código TUSS, Descrição, Valor Referência, botões de exemplo/salvar, alertas e tabela TUSS.
    -   **REFACTOR:** Assegurar uso de código TUSS sintético único por execução.
    -   **VERIFY:** `dotnet test "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln" --filter "FullyQualifiedName~TS_UI_ProcedimentosTest"`

-   [ ] **T6: Implementar `CommandCenterSdlcPage` e `TS_UI_CommandCenterSdlcTest` (Aba 5)**

    -   **Depends on:** `T1`
    -   **AC:** `AC6`
    -   **Files:** `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/CommandCenterSdlcPage.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/CommandCenterSdlc/TS_UI_CommandCenterSdlcTest.cs`
    -   **Sources:** `[^src-01]`, `[^src-02]`
    -   **Standards:** `none`
    -   **Skills:** `tdd-and-debugging.md`
    -   **RED:** Escrever `TF_01_ValidarBannerDemoKpisEFiltrosDeFluxos` e `TF_02_AlternarVisoesDiagramasEtapasArtefatosSreEGovernanca` em `TS_UI_CommandCenterSdlcTest.cs`.
    -   **GREEN:** Implementar `CommandCenterSdlcPage.cs` mapeando `.sdlc-demo-banner`, `.sdlc-kpi-grid`, filtros de fluxos e os 6 botões de `.diagram-switcher-bar`.
    -   **REFACTOR:** Validar visibilidade determinística de cada painel ao alternar as abas internas do Command Center.
    -   **VERIFY:** `dotnet test "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln" --filter "FullyQualifiedName~TS_UI_CommandCenterSdlcTest"`

-   [ ] **T7: Implementar `ContainersAgentesPage` e `TS_UI_ContainersAgentesTest` (Aba 6)**

    -   **Depends on:** `T1`
    -   **AC:** `AC7`
    -   **Files:** `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/ContainersAgentesPage.cs`, `careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/ContainersAgentes/TS_UI_ContainersAgentesTest.cs`
    -   **Sources:** `[^src-01]`, `[^src-02]`
    -   **Standards:** `none`
    -   **Skills:** `tdd-and-debugging.md`
    -   **RED:** Escrever `TF_01_ValidarContainersPersistentesECardsGvisor` e `TF_02_InspecionarLogsEManifestoYamlDosAgentes` em `TS_UI_ContainersAgentesTest.cs`.
    -   **GREEN:** Implementar `ContainersAgentesPage.cs` mapeando `.core-container-card`, `.agent-container-card`, `.container-deep-inspector`, logs `kubectl` e manifesto `runtimeClassName: gvisor`.
    -   **REFACTOR:** Garantir seleção explícita de diferentes etapas (`5A`, `5B`, `6`) e verificação da troca do pod inspecionado.
    -   **VERIFY:** `dotnet test "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln" --filter "FullyQualifiedName~TS_UI_ContainersAgentesTest"`

### Wave 3 - Documentação e Execução Regressiva Completa

-   [ ] **T8: Documentar suíte `Teste CarePlus_Clinica` e validar execução regressiva completa**

    -   **Depends on:** `T2`, `T3`, `T4`, `T5`, `T6`, `T7`
    -   **AC:** `AC8`
    -   **Files:** `careplus-workshop-lab-main/Teste CarePlus_Clinica/README.md`
    -   **Sources:** `[^src-01]`, `[^src-02]`
    -   **Standards:** `none`
    -   **Skills:** `tdd-and-debugging.md`
    -   **RED:** Executar validação da suíte completa verificando presença de documentação de comandos headless/visual e compatibilidade com `V2_QAStudioCP`.
    -   **GREEN:** Criar `README.md` em português detalhando estrutura `V2_QAStudioCP`, variáveis `.env`, execução `HEADLESS=true`/`false`, geração de relatórios HTML e como abrir a pasta diretamente no **QA Studio CP**.
    -   **REFACTOR:** Revisar formatação e links relativos.
    -   **VERIFY:** `dotnet test "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln"` e `dotnet test careplus-workshop-lab-main/careplus-workshop-lab-main/careplus-clinica-app/CarePlus.Clinica.sln`
