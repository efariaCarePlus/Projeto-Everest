# Intent: Suíte de Testes Automatizados CarePlus Clínica no padrão V2_QAStudioCP

-   **Change ID:** `qa-studio-careplus-clinica`
-   **Track:** `standard`
-   **Type:** `feature`
-   **Module claimed (`migration` only):** `N/A`
-   **Knowledge Catalog Standards to load:** `none`
-   **Skills to load:** `tdd-and-debugging.md`

<!-- disableFinding(FOOTNOTE_DUPLICATE) -->
<!-- disableFinding(LINK_RELATIVE_G3DOC) -->

## 1. Problem & Business Why

A aplicação **Care Plus — Gestão Clínica & Prévia de Reembolso** (`CarePlus.Clinica`, Angular 18 + .NET 8 Web API) possui testes unitários de backend (`CarePlus.Clinica.Tests`), mas ainda não conta com uma suíte de testes funcionais automatizados ponta a ponta (UI E2E) estruturada no padrão corporativo do **V2_QAStudioCP** (Playwright C# + xUnit + Page Object Model estático + `ActionsHelper` + `TestReporting`) na pasta dedicada `careplus-workshop-lab-main/Teste CarePlus_Clinica`. [^src-01] [^src-02]

-   **Who is affected:** Engenheiros de QA, desenvolvedores e analistas do Projeto Everest que validam regressivamente os fluxos clínicos e de governança SDLC da aplicação CarePlus Clínica e utilizam o ecossistema **QA Studio CP**.
-   **Impact today:** A validação fim a fim das 6 abas do portal web depende de execução manual no navegador e não gera evidências padronizadas (relatório HTML regressivo, screenshots e vídeos) nem permite abertura/manutenção direta no **V2_QAStudioCP**.
-   **Success signal:** Projeto completo em `careplus-workshop-lab-main/Teste CarePlus_Clinica` aderente 100% à estrutura base do `V2_QAStudioCP`, compilando sem erros e aprovando todos os testes automatizados (`TF_*`) contra a aplicação `CarePlus.Clinica` em `http://localhost:5000` (`HEADLESS=true` e modo visual), além de ser reconhecido nativamente pelo `V2_QAStudioCP` (`/api/project/open` e `/api/project/structure`).

## 2. Scope

-   **In Scope:**
    -   **Infraestrutura Base `V2_QAStudioCP` (`careplus-workshop-lab-main/Teste CarePlus_Clinica/`):** Criação de `TesteCarePlus_Clinica.sln`, `TesteCarePlus_Clinica.csproj` (`.NET 8`, `Microsoft.Playwright`, `xunit`, `xunit.runner.visualstudio`, `xRetry`, `Microsoft.NET.Test.Sdk`, `coverlet.collector`, `Microsoft.Extensions.Configuration.*`), `.env` e `.env.template` (`BASE_URL=http://localhost:5000`, `PROJECT_LANGUAGE=pt-BR`), `Scr/Config/ConfigLoader.cs`, `Scr/Core/Fixture.cs`, `Scr/Core/SetupTearDown.cs` (com uso nativo do navegador local `Channel = "msedge"` -> fallback `"chrome"` -> Chromium Playwright instalado via `playwright.ps1 install`), `Scr/Core/TestReporting/TestReporting.cs`, `Scr/Helpers/ActionsHelper.cs`, `Scr/Helpers/VarGlobalHelper.cs` e `Scr/Data/MassaDadosClinica.cs` (garantindo a presença da pasta canônica `Scr/Data/`). [^src-01]
    -   **Page Objects Estáticos (`Scr/Pages/*Page.cs`):** Mapeamento completo com métodos estáticos `public static ILocator <Prefixo><Nome>(IPage page)` sob `// Locators` para as 6 áreas da aplicação: `AtendimentosPage.cs`, `PacientesPage.cs`, `MedicosPage.cs`, `ProcedimentosPage.cs`, `CommandCenterSdlcPage.cs` e `ContainersAgentesPage.cs` (além de helper de navegação entre abas em `Scr/Helpers/NavegacaoPortalHelper.cs`). [^src-01] [^src-02]
    -   **Suítes Funcionais Automatizadas (`Tests/<Modulo>/TS_UI_<Modulo>Test.cs`):** Casos de teste `TF_XX_*` cobrindo fluxos positivos e validações de regra de negócio das 6 abas da aplicação CarePlus Clínica:
        1.  `TS_UI_AtendimentosTest.cs` (Aba 1: carregamento inicial, simulação de prévia Livre Escolha sem persistir, registro efetivo de atendimento e validação de reembolso R$ 0,00 na Rede Referenciada).
        2.  `TS_UI_PacientesTest.cs` (Aba 2: cadastro com CPF válido único e carteirinha `CP-XXXXXX-XX`, busca/filtro instantâneo, edição cadastral, bloqueio de carteirinha/CPF inválido ou duplicado e exclusão).
        3.  `TS_UI_MedicosTest.cs` (Aba 3: cadastro de médico com CPF único e rating 1..5 estrelas, filtro por nome/CRM/especialidade, edição, bloqueio de CPF duplicado e exclusão).
        4.  `TS_UI_ProcedimentosTest.cs` (Aba 4: preenchimento/cadastro de procedimento TUSS com valor de referência > 0, validação na tabela RN 566 e bloqueio de código TUSS vazio/valor inválido).
        5.  `TS_UI_CommandCenterSdlcTest.cs` (Aba 5: exibição do banner `SDLC_DEMO_MODE`, filtros de fluxos da esteira e alternância entre Diagrama 01, Diagrama 02, Grade de 7 Etapas, Artefatos, SRE Auto-Aprendiz e Governança).
        6.  `TS_UI_ContainersAgentesTest.cs` (Aba 6: listagem dos containers persistentes GKE Autopilot, cards efêmeros dos 7 agentes `gVisor` e inspeção de `kubectl logs` + manifesto YAML). [^src-02]
-   **Out of Scope:**
    -   Alterações no código-fonte de produção ou nos testes unitários existentes de `careplus-clinica-app` (`backend/` e `frontend/` permanecem intocados).
    -   Alterações no código-fonte da ferramenta gravadora em `C:\Projetos\V2_QAStudioCP`.
    -   Provisionamento de banco de dados externo Oracle 23ai ou cluster GKE Autopilot real (os testes E2E validam a aplicação rodando localmente com `CLINICA_REPOSITORY=memory` e `SDLC_DEMO_MODE=true`).
    -   Sincronização automática de Work Items remotos no Azure DevOps (nenhum PAT ou chamada externa ao Azure DevOps será executado).

## 3. Acceptance Criteria (Given / When / Then)

-   **AC1 (Estrutura Base Compatível com V2_QAStudioCP):** **Given** a pasta `careplus-workshop-lab-main/Teste CarePlus_Clinica`, **When** o projeto de automação é inspecionado e compilado com `dotnet build`, **Then** todos os diretórios e artefatos base exigidos pelo `V2_QAStudioCP` (`.sln`, `.csproj` contendo `xunit.runner.visualstudio` e `coverlet.collector`, `.env`, `.env.template`, `Scr/Config/ConfigLoader.cs`, `Scr/Core/Fixture.cs`, `Scr/Core/SetupTearDown.cs`, `Scr/Core/TestReporting/TestReporting.cs`, `Scr/Helpers/ActionsHelper.cs`, `Scr/Helpers/VarGlobalHelper.cs`, `Scr/Data/MassaDadosClinica.cs`, `Scr/Pages/*Page.cs` e `Tests/*/TS_UI_*Test.cs`) existem no formato canônico (`namespace CarePlusClinica.*`, `[Collection("PlaywrightCollection")]`, `[Trait("TestCaseId", ...)]`, `[RetryFact(2)]`, métodos `TF_*`) e compilam com `0` erros. [^src-01]
-   **AC2 (Aba 1 — Simulação de Prévia e Registro de Atendimento):** **Given** a aplicação `CarePlus.Clinica` em execução em `http://localhost:5000`, **When** a suíte `TS_UI_AtendimentosTest` executa os cenários de preenchimento Livre Escolha, simulação de prévia sem persistência, registro de atendimento e atendimento em médico da Rede Referenciada, **Then** o banner de prévia exibe `EM_PREVIA_REEMBOLSO` sem alterar a contagem antes de persistir, o registro adiciona o atendimento na grade com mensagem de sucesso, e o atendimento em Rede Referenciada calcula reembolso estimado `R$ 0,00` (`REALIZADO`). [^src-02]
-   **AC3 (Aba 2 — Ciclo Completo e Validações de Pacientes):** **Given** a Aba `2. Pacientes` aberta, **When** a suíte `TS_UI_PacientesTest` cadastra um novo beneficiário válido (`CP-XXXXXX-XX` e CPF de 11 dígitos único), filtra na busca `#pac-busca-input`, edita a descrição clínica, tenta cadastrar CPF inválido/duplicado e exclui o registro criado, **Then** o cadastro, filtro, edição e exclusão refletem imediatamente na tabela com hash LGPD truncado, e o cadastro inválido exibe alerta de erro sem persistir registro inconsistente. [^src-02]
-   **AC4 (Aba 3 — Ciclo Completo, Rating e CPF Único de Médicos):** **Given** a Aba `3. Médicos` aberta, **When** a suíte `TS_UI_MedicosTest` cadastra um médico com CPF único, CRM/UF e Rating `1..5`, filtra na busca `#med-busca-input`, edita a especialidade/rating, tenta reutilizar um CPF já existente e exclui o médico criado, **Then** cada operação CRUD atualiza a grade do corpo clínico com as estrelas correspondentes e a tentativa de CPF duplicado exibe mensagem de erro de unicidade. [^src-02]
-   **AC5 (Aba 4 — Catálogo e Validações de Procedimentos TUSS):** **Given** a Aba `4. Procedimentos TUSS` aberta, **When** a suíte `TS_UI_ProcedimentosTest` cadastra um novo procedimento TUSS válido e também submete um procedimento com código vazio ou valor `<= 0`, **Then** o procedimento válido aparece na tabela com prazos RN 566 (`7 dias úteis` / `30 dias corridos`) e a submissão inválida exibe mensagem de erro determinística. [^src-02]
-   **AC6 (Aba 5 — Command Center SDLC IA e Alternância de Visões):** **Given** a aplicação com `SDLC_DEMO_MODE=true` e a Aba `5. Command Center SDLC IA` selecionada, **When** a suíte `TS_UI_CommandCenterSdlcTest` filtra os fluxos (`Todos`, `Concluídos`, `Em Andamento`) e alterna pelas sub-visões (`Diagrama 01`, `Diagrama 02`, `Grade Detalhada das 7 Etapas`, `Artefatos`, `SRE Auto-Aprendiz` e `Governança`), **Then** o banner de demonstração, os KPIs da esteira e os painéis correspondentes a cada visão ficam visíveis sem erros de console/renderização. [^src-02]
-   **AC7 (Aba 6 — Monitor de Containers GKE & Inspetor gVisor):** **Given** a Aba `6. Containers dos Agentes (GKE & gVisor)` selecionada, **When** a suíte `TS_UI_ContainersAgentesTest` valida a grade de containers persistentes e clica nos cards de containers efêmeros dos agentes (`5A`, `5B`, `6`), **Then** o inspetor técnico exibe os `kubectl logs`, variáveis/volumes e o manifesto YAML `runtimeClassName: gvisor` do agente selecionado. [^src-02]
-   **AC8 (Execução Automatizada Regressiva Sem Flakiness):** **Given** `CarePlus.Clinica` ativa em `http://localhost:5000`, navegador local disponível (`msedge`/`chrome` ou binário provisionado via `playwright.ps1 install chromium`) e `HEADLESS=true`, **When** `dotnet test "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln"` (e os testes unitários existentes da solução `CarePlus.Clinica.sln`) são executados, **Then** 100% dos testes `TF_*` e unitários são descobertos pelo `xunit.runner.visualstudio` e passam com código de saída `0`. [^src-01] [^src-02]

## 4. Open Questions (`[NEEDS CLARIFICATION]`)

-   None.

## Sources

[^src-01]: [`Padrao Corporativo V2_QAStudioCP`](../../sources/standards/v2-qastudiocp-padrao.md)
[^src-02]: [`Aplicacao CarePlus Clinica`](../../sources/domain/careplus-clinica-app.md)
