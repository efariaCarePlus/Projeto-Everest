---
type: CapabilitySpec
title: "Suite Automatizada CarePlus Clinica (Padrao V2_QAStudioCP)"
description: "Especificacao viva da suite E2E Playwright C# + xUnit da aplicacao CarePlus Clinica no padrao V2_QAStudioCP."
status: "active"
read_budget_bytes: 40960
generated:
  by: "agentic-sdd/4.0.0"
  at: "2026-12-10T12:49:00Z"
tags: ["qa", "playwright", "v2-qastudiocp", "careplus-clinica"]
---

# Capability: Suite Automatizada CarePlus Clinica (Padrao V2_QAStudioCP)

<!-- disableFinding(LINK_RELATIVE_G3DOC) -->

## 1. Overview & Invariants

Suíte E2E localizada em `careplus-workshop-lab-main/Teste CarePlus_Clinica/`, compatível com abertura direta no **QA Studio CP** (`/api/project/open` e `/api/project/structure`) e execução via CLI (`dotnet test`). [^src-01] [^src-02]

-   **Invariante POM:** Classes `public static class <Modulo>Page` em `Scr/Pages/` contendo apenas locators estáticos `public static ILocator <Prefixo><Elemento>(IPage page)`. [^src-01]
-   **Invariante de Suíte:** Classes `TS_UI_<Modulo>Test` em `Tests/<Modulo>/` com `[Collection("PlaywrightCollection")]`, `[Trait("TestCaseId", ...)]`, `[RetryFact]` e métodos `TF_XX_*` reportando em `TestReporting`. [^src-01]

## 2. Verified Scenarios (`20/20` `TF_*`)

-   **Smoke (`TS_UI_InfraestruturaBaseTest`):** `TF_01` — `ConfigLoader.BaseURL`, cabeçalho principal e navegação pelas 6 abas.
-   **Aba 1 (`TS_UI_AtendimentosTest`):** `TF_01..TF_04` — Simulação idempotente sem persistir, registro Livre Escolha com teto contratual (`R$ 450.00`), Rede Referenciada (`R$ 0.00`) e mensagens negativas para valor `0` e `-25`. [^src-02]
-   **Aba 2 (`TS_UI_PacientesTest`):** `TF_01..TF_04` — CRUD completo com CPF único + hash LGPD, filtro, mensagens de nome vazio, CPF inválido, CPF/Carteirinha duplicados e busca vazia. [^src-02]
-   **Aba 3 (`TS_UI_MedicosTest`):** `TF_01..TF_04` — CRUD completo com Rating `4★ -> 5★`, exemplo automático, mensagens de campos vazios, CPF inválido e CPF/CRM duplicados. [^src-02]
-   **Aba 4 (`TS_UI_ProcedimentosTest`):** `TF_01..TF_02` — Exemplo automático, cadastro TUSS com prazos RN 566 e bloqueio de campos vazios ou valor negativo (`-50`). [^src-02]
-   **Aba 5 (`TS_UI_CommandCenterSdlcTest`):** `TF_01..TF_03` — Banner Demo, KPIs, reinício de simulação HIL, alternância das 6 sub-visões e mensagens negativas na Governança sem ID. [^src-02]
-   **Aba 6 (`TS_UI_ContainersAgentesTest`):** `TF_01..TF_02` — Containers persistentes, 7 cards `gVisor` e inspeção de `kubectl logs` + YAML (`Etapas 5A e 6`). [^src-02]

## Sources

[^src-01]: [`Padrao Corporativo V2_QAStudioCP`](../sources/standards/v2-qastudiocp-padrao.md)
[^src-02]: [`Aplicacao CarePlus Clinica`](../sources/domain/careplus-clinica-app.md)
