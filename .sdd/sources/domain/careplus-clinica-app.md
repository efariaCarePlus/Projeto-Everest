---
type: SourceTwin
title: "Aplicacao CarePlus Clinica"
description: "Modulos funcionais, regras de dominio, validacoes e seletores UI da aplicacao CarePlus Clinica (Angular 18 + .NET 8 Web API)."
resource: "careplus-workshop-lab-main/careplus-workshop-lab-main/careplus-clinica-app/README.md"
status: "stable"
tags: ["domain", "careplus-clinica", "angular", "dotnet"]
source_id: "02"
sha256: "4558fba6f4344645f83a61187032370665017cdab41904ecb992fcd37c62603a"
tier: "verified"
role: "active"
superseded_by: ""
sensitivity: "confidential"
read_budget_bytes: 40960
generated:
  by: "sdd-context-builder/4.0.0"
  at: "2026-12-08T19:23:00Z"
sources:
  - id: "02"
    resource: "careplus-workshop-lab-main/careplus-workshop-lab-main/careplus-clinica-app/README.md"
    title: "Aplicacao CarePlus Clinica"
    sha256: "4558fba6f4344645f83a61187032370665017cdab41904ecb992fcd37c62603a"
    last_modified: "2026-12-07T16:44:01Z"
---

# Aplicacao CarePlus Clinica

## Business Rules & Invariants

-   **BR-01 (Navegação Principal em 6 Abas):** O cabeçalho renderiza `<h1>Care Plus — Gestão Clínica & Prévia de Reembolso (ANS RN 566)</h1>` e a barra `.cp-tabs` com 6 abas: `1. Atendimentos & Reembolso` (aba inicial padrão), `2. Pacientes`, `3. Médicos`, `4. Procedimentos TUSS`, `5. Command Center SDLC IA (Diagramas 01 & 02 Ao Vivo)` e `6. Containers dos Agentes (GKE & gVisor)` (`frontend/src/app/app.component.html:36-79`).
-   **BR-02 (Aba 1 — Atendimentos & Prévia de Reembolso):**
    -   Permite selecionar `idPaciente`, `idMedico`, `codigoTuss`, informar `valorCobradoRecibo` (`> 0`), acionar `✨ Preencher Exemplo Livre Escolha`, `🧪 Simular Prévia (Sem Persistir)` (exibe `.sdlc-banner-alert` com `Prévia Simulada (não persistida):` sem gravar linha adicional na tabela) e `✅ Registrar Atendimento` (persiste atendimento na grade e exibe mensagem de sucesso) (`app.component.html:83-180`, `ClinicaService.cs:293-366`).
    -   Regra de cálculo: Na `REDE_REFERENCIADA` (`credenciadoRedeReferenciada = true`), `valorReembolsoEstimado = 0,00` e `statusAtendimento = REALIZADO`; na `LIVRE_ESCOLHA_REEMBOLSO` com carência cumprida, `valorReembolsoEstimado = min(valorCobradoRecibo, valorReferenciaTabelaInterna * fatorPlano)` e `statusAtendimento = EM_PREVIA_REEMBOLSO`; sem carência cumprida, `statusAtendimento = NEGADO_CARENCIA` (`ClinicaService.cs:328-353`).
-   **BR-03 (Aba 2 — CRUD e Validações de Pacientes):**
    -   Campos com IDs dedicados: `#pac-nome`, `#pac-carteirinha` (regex `^CP-\d{6}-\d{2}$`), `#pac-cpf` (11 dígitos numéricos únicos, formatado `000.000.000-00`), `#pac-plano` (`489012231`, `489012232`, `489012233`), `#pac-descricao`, `#pac-carencia` (checkbox) e busca instantânea `#pac-busca-input` (`app.component.html:183-425`, `ClinicaService.cs:59-153`).
    -   Suporta botões auxiliares (`🎲 Gerar CPF Válido`, `🔄 Gerar Carteirinha`, `✨ Preencher Exemplo Válido`), cadastro (`💾 Cadastrar / Salvar Paciente`), edição (`✏️ Editar` -> `💾 Salvar Alterações do Paciente #ID`), exclusão (`🗑️ Excluir`) e rejeição determinística para CPF/carteirinha inválidos ou duplicados.
-   **BR-04 (Aba 3 — CRUD, CPF Único e Rating de Médicos):**
    -   Campos com IDs dedicados: `#med-nome`, `#med-crm`, `#med-cpf` (11 dígitos únicos), `#med-uf`, `#med-esp`, `#med-rating` (1 a 5 estrelas), `#med-cred` (checkbox Rede Referenciada), `#med-foto-input` (PNG/JPEG/WEBP até 2 MB) e filtro `#med-busca-input` (`app.component.html:428-750`, `ClinicaService.cs:167-277`).
    -   Suporta botões auxiliares (`🎲 Gerar CPF Válido`, `✨ Preencher Médico de Exemplo`), cadastro, edição, exclusão e validação de campos obrigatórios e unicidade de CPF.
-   **BR-05 (Aba 4 — Catálogo de Procedimentos TUSS):**
    -   Campos `input[name="codigoTuss"]`, `input[name="descricao"]`, `input[name="valorRef"]` (`> 0`), botões `✨ Preencher Procedimento de Exemplo` e `💾 Cadastrar Procedimento`, além da listagem com prazos RN 566 (`app.component.html:753-814`, `ClinicaService.cs:279-289`).
-   **BR-06 (Abas 5 e 6 — Command Center SDLC IA & Containers GKE/gVisor):**
    -   Com `SDLC_DEMO_MODE=true`, a Aba 5 exibe `.sdlc-demo-banner`, seletor de fluxos (`Todos`, `✅ Já Executados / Concluídos`, `⏳ Em Andamento / Aguardando HIL`), KPIs e alternância de visões (`Diagrama 01`, `Diagrama 02`, `Grade Detalhada das 7 Etapas`, `Entregas, Racional & Artefatos`, `SRE Auto-Aprendiz`, `Skills, Prompts & Scripts por Área`); a Aba 6 exibe os containers persistentes, os 7 cards `.agent-container-card` (`gVisor`) e o inspetor técnico `kubectl logs` + manifesto YAML (`app.component.html:826-3394`).

## Schema & Interface Contracts

Asset / Endpoint | Kind | Specification | Source Location
:--------------- | :--- | :------------ | :--------------
`GET/POST/PUT/DELETE /api/pacientes` | `api` | CRUD de beneficiários com HMAC-SHA256 (`IdBeneficiarioHash`), validação `CP-XXXXXX-XX` e CPF único | `Controllers/PacientesController.cs`, `Services/ClinicaService.cs`
`GET/POST/PUT/DELETE /api/medicos` | `api` | CRUD do corpo clínico com CPF único, CRM/UF obrigatório, rating `1..5` e foto Base64 opcional | `Controllers/MedicosController.cs`, `Services/ClinicaService.cs`
`GET/POST /api/procedimentos` | `api` | Listagem e cadastro de procedimentos TUSS (`valorReferenciaTabelaInterna > 0`) | `Controllers/ProcedimentosController.cs`
`GET/POST /api/atendimentos` & `/simular-previa` | `api` | Simulação sem persistência e registro de atendimento com cálculo de reembolso | `Controllers/AtendimentosController.cs`
`GET /api/sdlc/dashboard` & `/healthz` | `api` | Telemetria do Command Center SDLC IA (`SDLC_DEMO_MODE=true`) e healthcheck HTTP 200 | `Controllers/SdlcDashboardController.cs`, `Program.cs:113`

## Data Dependencies & Outline

-   **Reads:** Estado em memória inicializado por `InMemoryClinicaRepository` (`CLINICA_REPOSITORY=memory`, padrão local em `http://localhost:5000`).
-   **Writes:** Mutações em memória durante a sessão de testes via endpoints REST `/api/*` acionados pela interface Angular 18.

## Gaps & Unknowns

-   None.
