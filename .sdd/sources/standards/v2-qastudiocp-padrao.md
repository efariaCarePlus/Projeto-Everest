---
type: SourceTwin
title: "Padrao Corporativo V2_QAStudioCP"
description: "Arquitetura base e regras imutaveis de projetos de automacao Playwright C# + xUnit gerados pelo V2_QAStudioCP."
resource: "C:/Projetos/V2_QAStudioCP/BLINDAGEM_E_REGRAS_IMUTAVEIS.md"
status: "stable"
tags: ["standards", "playwright", "xunit", "pom"]
source_id: "01"
sha256: "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"
tier: "verified"
role: "active"
superseded_by: ""
sensitivity: "confidential"
read_budget_bytes: 40960
generated:
  by: "sdd-context-builder/4.0.0"
  at: "2026-12-08T19:23:00Z"
sources:
  - id: "01"
    resource: "C:/Projetos/V2_QAStudioCP/BLINDAGEM_E_REGRAS_IMUTAVEIS.md"
    title: "Padrao Corporativo V2_QAStudioCP"
    sha256: "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"
    last_modified: "2026-12-08T19:21:19Z"
---

# Padrao Corporativo V2_QAStudioCP

## Business Rules & Invariants

-   **BR-01 (Estrutura de Diretórios Imutável):** Todo projeto compatível com `V2_QAStudioCP` (`/api/project/create`, `/api/project/open`, `/api/project/structure`) deve conter na pasta raiz da suíte: `<ProjectName>.csproj`, `<ProjectName>.sln`, `.env`, `.env.template`, `Scr/Config/ConfigLoader.cs`, `Scr/Core/Fixture.cs`, `Scr/Core/SetupTearDown.cs`, `Scr/Core/TestReporting/TestReporting.cs`, `Scr/Helpers/ActionsHelper.cs`, `Scr/Helpers/VarGlobalHelper.cs`, `Scr/Pages/<Nome>Page.cs`, `Scr/Data/` e `Tests/<NomePagina>/TS_UI_<NomePagina>Test.cs` (`Endpoints/ProjectEndpoints.cs:208-217`, `BLINDAGEM_E_REGRAS_IMUTAVEIS.md:68-73`).
-   **BR-02 (Convenções de Nomenclatura POM & Suíte):**
    -   Page Object Model (POM): `public static class <Nome>Page` em `Scr/Pages/<Nome>Page.cs` dentro do namespace `<RootNamespace>.Scr.Pages`, expondo métodos estáticos `public static ILocator <Prefixo><Elemento>(IPage page) => ...;` sob `// Locators` com prefixos semânticos (`Button`, `Input`, `Select`, `CheckBox`, `Label`, `Element`) (`BLINDAGEM_E_REGRAS_IMUTAVEIS.md:119-121`, `Generators/PageGenerator.cs:25-54`).
    -   Classe de Suíte de Testes: Prefixo `TS_UI` / `TS_UI_<NomeDaPagina>Test` em `Tests/<NomeDaPagina>/TS_UI_<NomeDaPagina>Test.cs` no namespace `<RootNamespace>.TestesFuncionais.<NomeDaPagina>`, decorada com `[Collection("PlaywrightCollection")]` (`Generators/TestGenerator.cs:45-74`).
    -   Método de Caso de Teste: Prefixo obrigatório `TF_` (ex.: `TF_01_...`), decorado com `[Trait("TestCaseId", "...")]` e `[RetryFact(2)]`, inicializando `TestReporting.Begin(fixture)` no construtor e finalizando com `await TestReporting.EndAsync(_page, success)` no bloco `finally` (`Generators/TestGenerator.cs:78-235`).
-   **BR-03 (Separação POM vs ActionsHelper):** As interações na classe de teste utilizam `using static <RootNamespace>.Scr.Pages.<Nome>Page;` combinadas aos métodos de `ActionsHelper` (`ClicarAsync`, `PreencherAsync`, `SelecionarOpcaoAsync`, `MarcarAsync`, `DesmarcarAsync`, `ValidarVisivelAsync`, `ValidarOcultoAsync`, `ValidarTextoAsync`, `ValidarValorAsync`, `ObterTextoAsync`, `ObterValorAsync`, `CapturarAsync`) e `VarGlobalHelper` (`Definir`, `Obter`, `GravarVariavelEstatica`) (`Generators/ActionsHelperGenerator.cs:19-283`, `CodeGenerator.cs:114-196`).
-   **BR-04 (Hierarquia de Seletores Semânticos Playwright):** Prioridade estrita para seletores resilientes do Playwright (`GetByRole`, `GetByLabel`, `GetByPlaceholder`, `Locator("#id")`, `Locator().Filter(...)`, `GetByText`) evitando XPaths frágeis (`BLINDAGEM_E_REGRAS_IMUTAVEIS.md:99-103`).
-   **BR-05 (Execução Local, CI Headless e Evidências):** `SetUpTearDown` suporta `HEADLESS=true` (ou variáveis de pipeline `CI`, `TF_BUILD`) para execução automatizada sem UI, e em modo visual grava vídeos `.webm` + screenshots por passo e gera relatório HTML paginado `Teste Regressivo <Data> - Parte 01.html` (`Endpoints/ProjectEndpoints.cs:352-471`).

## Schema & Interface Contracts

Asset / Endpoint | Kind | Specification | Source Location
:--------------- | :--- | :------------ | :--------------
`TesteCarePlus_Clinica.csproj` | `schema` | SDK `Microsoft.NET.Sdk`, `net8.0` / `net9.0`, pacotes `Microsoft.Playwright`, `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk`, `xRetry`, `coverlet.collector` | `Endpoints/ProjectEndpoints.cs:219-250`
`Scr/Config/ConfigLoader.cs` | `api` | `namespace <RootNamespace>.Core`, `ConfigLoader.BaseURL` lendo `BASE_URL` (fallback `http://localhost:5000`) | `Endpoints/ProjectEndpoints.cs:291-310`
`Scr/Core/Fixture.cs` & `SetupTearDown.cs` | `api` | `[CollectionDefinition("PlaywrightCollection", DisableParallelization = true)]`, `IAsyncLifetime`, Edge/Chromium fallback, `GotoAsync(ConfigLoader.BaseURL)` | `Endpoints/ProjectEndpoints.cs:314-473`
`Scr/Core/TestReporting/TestReporting.cs` | `api` | `namespace <RootNamespace>.TestesFuncionais.Support`, `Begin(fixture)`, `EndAsync(page, success)`, `GenerateReport()` | `Endpoints/ProjectEndpoints.cs:476-1379`
`Scr/Helpers/ActionsHelper.cs` | `api` | `namespace <RootNamespace>.Scr.Helpers`, wrappers assíncronos de clique, preenchimento, select, check/uncheck e asserções Playwright | `Generators/ActionsHelperGenerator.cs:17-285`

## Data Dependencies & Outline

-   **Reads:** Variáveis de ambiente `BASE_URL`, `HEADLESS`, `ADMIN_USER`, `ADMIN_PASS` e arquivo `.env` na raiz da suíte.
-   **Writes:** Evidências locais em `bin/<Config>/<TFM>/TestReport/` (`screenshots/`, `videos/`, relatórios HTML) quando `HEADLESS=false`.

## Gaps & Unknowns

-   None.
