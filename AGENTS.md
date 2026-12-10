# AGENTS.md — Repository Engineering Contract

## 1. Build, Test & Lint Commands

-   **Build:** `dotnet build "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln"`
-   **Test:** `dotnet test -e HEADLESS=true "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln"`
-   **Lint:** `dotnet format "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln" --verify-no-changes`
-   Commands must be portable (no machine-specific absolute paths); requires `.NET 8 SDK` (`dotnet`) on `PATH` and `CarePlus.Clinica` running on `http://localhost:5000` (`SDLC_DEMO_MODE=true`).
-   **Documentation & Code Language:**
    `Docs in Portuguese, code identifiers in English`

<!-- sdd:repo-map:start (managed by /agentic-sdd close; edit outside these markers) -->

## Repository Map

Path | Purpose
:--- | :------
`careplus-workshop-lab-main/Teste CarePlus_Clinica/` | Suíte corporativa E2E Playwright C# + xUnit no padrão `V2_QAStudioCP`
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/` | Core (`Fixture`, `SetupTearDown`, `TestReporting`), `ConfigLoader`, `ActionsHelper`, `MassaDadosClinica` e Page Objects estáticos (`Pages/*Page.cs`)
`careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/` | Suítes funcionais `TS_UI_*Test.cs` (positivos, negativos e validações de mensagens das 6 abas)
`careplus-workshop-lab-main/careplus-workshop-lab-main/careplus-clinica-app/` | Aplicação alvo CarePlus Clínica (Angular 18 + ASP.NET Core 8 Web API)
`.sdd/` | Spec-Driven Development bundle (`OKF v0.2`: specs, Source Twins, changes)

<!-- sdd:repo-map:end -->
<!-- sdd:architecture:start (managed by /agentic-sdd close) -->

## Architecture at a Glance

-   **Suíte de Automação (`Teste CarePlus_Clinica`):** `.NET 8`, `Microsoft.Playwright` (`1.59.0`), `xUnit` + `xRetry`, coleção serializada `PlaywrightCollection` (`DisableParallelization = true`) com fallback `msedge -> chrome -> chromium`.
-   **Padrão `V2_QAStudioCP`:** Page Objects estáticos em `Scr/Pages/*Page.cs` expondo exclusivamente `ILocator` sob `// Locators`, combinados a `ActionsHelper`, `VarGlobalHelper`, `MassaDadosClinica` e relatórios HTML paginados em `TestReporting`.
-   **Aplicação Alvo (`CarePlus.Clinica`):** Portal Angular 18 + API .NET 8 servidos localmente em `http://localhost:5000` (`CLINICA_REPOSITORY=memory`, `SDLC_DEMO_MODE=true`).
-   Details, diagrams and data flows:
    [`.sdd/architecture.md`](.sdd/architecture.md) · capability specs:
    [`.sdd/specs/qa-studio-careplus-clinica.md`](.sdd/specs/qa-studio-careplus-clinica.md). <!-- sdd:architecture:end -->

<!-- sdd:invariants:start (managed by /agentic-sdd close) -->

## Project Invariants

-   Toda nova página ou suíte em `careplus-workshop-lab-main/Teste CarePlus_Clinica/` deve preservar 100% da estrutura canônica do `V2_QAStudioCP` (`Scr/Pages/<Modulo>Page.cs` estático com `// Locators` e `Tests/<Modulo>/TS_UI_<Modulo>Test.cs` com métodos `TF_XX_*`, `[Trait("TestCaseId", ...)]` e `[RetryFact]`) para manter abertura nativa no **QA Studio CP** (`.sdd/specs/qa-studio-careplus-clinica.md`).
-   Cenários de unicidade (CPF, Carteirinha, CRM, TUSS) devem gerar massas sintéticas únicas via `MassaDadosClinica` e limpar registros temporários ao final do teste para garantir idempotência (`.sdd/specs/qa-studio-careplus-clinica.md`). <!-- sdd:invariants:end -->

## 2. Git & Environments

-   **Default / Base branch:** `main`
-   **Protected branches:** `main, master, develop, uat, staging, release/*`
-   **Allowed target branches for PR:** `main, develop`
-   **Branch naming convention:** `sdd/<id>` (or `<type>/<id>`)
-   **Merge strategy:** `local` (`local` merges via `git merge --no-ff` and
    archives immediately; set `merge_strategy: "pr"` in `.sdd/state.yaml` to
    open a Pull Request and park in `phase: review` until `/agentic-sdd finish`)
-   **Commit style:** `sdd(<id>): <event> - <summary>` (Conventional Commits
    compatible)

## 3. Architecture & Coding Invariants

-   Follow the Agentic SDD (`/agentic-sdd`) workflow (`SKILL.md`). All OKF v0.2
    bundle artifacts (`index.md`, `log.md`, `architecture.md`, `specs/*.md`,
    `decisions/*.md`, `sources/**/*.md`), `state.yaml`, and change artifacts
    live in `.sdd/` (keeping `docs/` clean for user-authored project documents).
-   **Two-Hop OKF v0.2 Context:** Always run `sdd.cmd status` and read
    `AGENTS.md`, `.sdd/state.yaml`, `.sdd/index.md`, and the top of
    `.sdd/log.md` first (`<= 25 KB`).
-   **Strict Quarantine & Phase 0 Subagent:** Never read `raw_inputs/` from the
    main orchestrator or outside `/agentic-sdd context` (`sdd-context-builder`).
    Read `.sdd/sources/<category>/<slug>.md` OKF v0.2 Source Twins instead.
-   **Enterprise Knowledge Catalog (`Tier 0A` — Optional via
    `.sdd/state.yaml`):** When `knowledge_catalog.enabled: true`, query the
    `sdd-knowledge-catalog` MCP server before designing or coding, and log
    `KC_LOAD:` receipts in `.sdd/changes/<id>/log.md`.
-   **Companion Skills (`Tier 0B` & `Tier 1-3`):** Load matched domain skills
    before designing or coding, and log `SKILL_LOAD:` receipts in
    `.sdd/changes/<id>/log.md`.

## 4. Do not

-   Do not commit `raw_inputs/`, secrets, or `.env` files.
-   Do not run `gcloud dataplex` or `curl` via shell/CLI to read Knowledge
    Catalog entries; always use the native `sdd-knowledge-catalog` MCP tools.
-   Do not edit production code outside `phase: build`.
-   Do not push directly to protected branches or run `git add -A` /
    `git commit -a`.
