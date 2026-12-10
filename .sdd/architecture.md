---
type: Architecture
title: "Architecture - Projeto Everest"
description: "Arquitetura da suite de automacao E2E CarePlus Clinica no padrao V2_QAStudioCP."
status: "stable"
read_budget_bytes: 40960
generated: { by: "agentic-sdd/4.0.0", at: "2026-12-10T12:49:00Z" }
tags: ["playwright", "xunit", "v2-qastudiocp", "careplus-clinica"]
---

# Architecture (as built)

## Purpose

Suíte corporativa de testes funcionais automatizados ponta a ponta (`TesteCarePlus_Clinica`) construída no padrão **V2_QAStudioCP** para validar regressivamente os fluxos positivos, negativos e mensagens das 6 abas da aplicação **CarePlus Clínica** (`http://localhost:5000`).

## Components

Component | Path | Responsibility
--------- | ---- | --------------
Config & Core | `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Config` & `Scr/Core` | `ConfigLoader`, `PlaywrightCollection`, `SetUpTearDown` (`msedge -> chrome -> chromium`) e `TestReporting`
Helpers & Data | `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Helpers` & `Scr/Data` | `ActionsHelper`, `VarGlobalHelper`, `NavegacaoPortalHelper` e `MassaDadosClinica`
Static Page Objects | `careplus-workshop-lab-main/Teste CarePlus_Clinica/Scr/Pages/*Page.cs` | Mapeamento estático de `ILocator` das 6 abas do portal clínico
Functional Suites | `careplus-workshop-lab-main/Teste CarePlus_Clinica/Tests/*/TS_UI_*Test.cs` | 7 suítes (`20` casos `TF_*`) cobrindo fluxos positivos, negativos e mensagens
Target Web/API App | `careplus-workshop-lab-main/careplus-workshop-lab-main/careplus-clinica-app` | Portal Angular 18 + API ASP.NET Core 8 (`SDLC_DEMO_MODE=true`)

## Flows

```mermaid
flowchart LR
    Runner["dotnet test (xUnit + xRetry)"] --> Fixture["SetUpTearDown (Playwright)"]
    Suites["TS_UI_*Test (20 testes TF_*)"] --> Helpers["ActionsHelper & NavegacaoPortalHelper"]
    Suites --> POM["Scr/Pages/*Page.cs"]
    Helpers --> Fixture
    POM --> Fixture
    Fixture --> Portal["CarePlus Clinica (http://localhost:5000)"]
    Suites --> Report["TestReporting (HTML / Screenshots / Videos)"]
```

## Data stores and external systems

Name | Type | Owned by | Notes
---- | ---- | -------- | -----
`InMemoryClinicaRepository` | In-Memory Store | `CarePlus.Clinica.Api` | Repositório sintético local usado nos testes E2E
`TestReport/` | Local Artifacts | `TestReporting` | Relatórios HTML paginados, screenshots e vídeos `.webm` (modo visual)

## How to build, test and run

-   Build: `dotnet build "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln"`
-   Test (Headless): `dotnet test -e HEADLESS=true "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln"`
-   Lint: `dotnet format "careplus-workshop-lab-main/Teste CarePlus_Clinica/TesteCarePlus_Clinica.sln" --verify-no-changes`

## Known constraints

-   Manter compatibilidade estrutural estrita com `V2_QAStudioCP` (`.sdd/specs/qa-studio-careplus-clinica.md`).
