# Suíte de Testes Automatizados — CarePlus Clínica (Padrão V2_QAStudioCP)

Suíte corporativa de testes funcionais automatizados ponta a ponta (**Playwright C# + .NET 8 + xUnit + xRetry + Page Object Model estático**) construída 100% no padrão base do **V2_QAStudioCP** para validação regressiva da aplicação **Care Plus — Gestão Clínica & Prévia de Reembolso (ANS RN 566)**.

---

## 1. Estrutura do Projeto (Compatível com V2_QAStudioCP)

```text
Teste CarePlus_Clinica/
├── TesteCarePlus_Clinica.sln                   # Solution Visual Studio
├── TesteCarePlus_Clinica.csproj                # Projeto .NET 8 (Playwright + xUnit + xRetry)
├── .env / .env.template                        # Configuração local (BASE_URL=http://localhost:5000)
├── Scr/
│   ├── Config/
│   │   └── ConfigLoader.cs                     # Carregamento de BASE_URL e credenciais
│   ├── Core/
│   │   ├── Fixture.cs                          # [CollectionDefinition("PlaywrightCollection")]
│   │   ├── SetupTearDown.cs                    # IAsyncLifetime (msedge -> chrome -> chromium)
│   │   └── TestReporting/
│   │       └── TestReporting.cs                # Relatório HTML paginado + screenshots + vídeos .webm
│   ├── Data/
│   │   └── MassaDadosClinica.cs                # Geração dinâmica de CPFs, carteirinhas, CRMs e TUSS únicos
│   ├── Helpers/
│   │   ├── ActionsHelper.cs                    # Ações corporativas (ClicarAsync, PreencherAsync, ValidarTextoAsync...)
│   │   ├── VarGlobalHelper.cs                  # Variáveis globais de sessão
│   │   └── NavegacaoPortalHelper.cs            # Troca resiliente entre as 6 abas do portal
│   └── Pages/
│       ├── AtendimentosPage.cs                 # POM estático — Aba 1 (Atendimentos & Reembolso)
│       ├── PacientesPage.cs                    # POM estático — Aba 2 (Pacientes)
│       ├── MedicosPage.cs                      # POM estático — Aba 3 (Médicos)
│       ├── ProcedimentosPage.cs                # POM estático — Aba 4 (Procedimentos TUSS)
│       ├── CommandCenterSdlcPage.cs            # POM estático — Aba 5 (Command Center SDLC IA)
│       └── ContainersAgentesPage.cs            # POM estático — Aba 6 (Containers GKE & gVisor)
└── Tests/
    ├── Smoke/TS_UI_InfraestruturaBaseTest.cs
    ├── Atendimentos/TS_UI_AtendimentosTest.cs
    ├── Pacientes/TS_UI_PacientesTest.cs
    ├── Medicos/TS_UI_MedicosTest.cs
    ├── Procedimentos/TS_UI_ProcedimentosTest.cs
    ├── CommandCenterSdlc/TS_UI_CommandCenterSdlcTest.cs
    └── ContainersAgentes/TS_UI_ContainersAgentesTest.cs
```

---

## 2. Cobertura de Cenários (Positivos, Negativos e Validações de Mensagens)

| Suíte (`TS_UI_*`) | Casos de Teste (`TF_*`) | Cobertura Funcional & Mensagens Validadas |
| :--- | :--- | :--- |
| **`TS_UI_InfraestruturaBaseTest`** | `TF_01` | Carregamento de `ConfigLoader.BaseURL`, cabeçalho principal e navegação pelas 6 abas. |
| **`TS_UI_AtendimentosTest`** | `TF_01` a `TF_04` | **Positivos:** Preenchimento Livre Escolha, simulação idempotente sem persistir (`EM_PREVIA_REEMBOLSO`), registro com teto contratual (`R$ 450.00`) e atendimento em Rede Referenciada (`R$ 0.00` / `REALIZADO`).<br>**Negativos & Mensagens:** Bloqueio para recibo `R$ 0,00` e valor negativo (`-25`). |
| **`TS_UI_PacientesTest`** | `TF_01` a `TF_04` | **Positivos:** Cadastro com CPF único + carteirinha `CP-XXXXXX-XX` + hash LGPD, filtro instantâneo, edição e exclusão.<br>**Negativos & Mensagens:** Nome obrigatório vazio, CPF com dígitos repetidos/incompleto, CPF duplicado (`Regra AB#31`), carteirinha duplicada na API e busca sem resultados. |
| **`TS_UI_MedicosTest`** | `TF_01` a `TF_04` | **Positivos:** Cadastro com CPF único + Rating `4★` -> edição para `5★`, filtro por CRM, preenchimento de exemplo e exclusão.<br>**Negativos & Mensagens:** Nome/CRM/Especialidade vazios, CPF inválido, CPF duplicado (`Regra AB#33`) e CRM/UF duplicado na API. |
| **`TS_UI_ProcedimentosTest`** | `TF_01` a `TF_02` | **Positivos:** Preenchimento de exemplo, cadastro TUSS inédito e validação de prazos RN 566 (`7 dias úteis` / `30 dias corridos`).<br>**Negativos & Mensagens:** Código/Descrição vazios e valor de referência negativo (`<= 0`). |
| **`TS_UI_CommandCenterSdlcTest`** | `TF_01` a `TF_03` | **Positivos:** Banner `DEMONSTRAÇÃO`, KPIs, filtros de fluxos e alternância pelas 6 sub-visões.<br>**Negativos & Mensagens:** Bloqueio ao sugerir Source Twin sem ID e Script Reutilizável sem ID na Governança HIL. |
| **`TS_UI_ContainersAgentesTest`** | `TF_01` a `TF_02` | **Positivos:** Banner `DEMONSTRAÇÃO`, containers persistentes GKE Autopilot, 7 cards efêmeros `gVisor` e inspeção de `kubectl logs` + YAML (`Etapa 5A` e `Etapa 6`). |

---

## 3. Como Executar os Testes

1. Certifique-se de que a aplicação **CarePlus Clínica** esteja rodando em `http://localhost:5000` (pelo atalho **CarePlus Clínica** na Área de Trabalho).
2. **Modo Headless (Rápido / CI):**
   ```powershell
   dotnet test -e HEADLESS=true "TesteCarePlus_Clinica.sln"
   ```
3. **Modo Visual (Com navegador aberto, screenshots passo a passo e relatório HTML):**
   ```powershell
   dotnet test -e HEADLESS=false "TesteCarePlus_Clinica.sln"
   ```
   Os relatórios HTML e capturas de tela são gerados automaticamente em `bin/Debug/net8.0/TestReport/`.

---

## 4. Como Abrir no QA Studio CP (`V2_QAStudioCP`)

1. Inicie o **QA Studio CP**.
2. Na tela inicial, clique em **Abrir Projeto Existente** e selecione esta pasta (`Teste CarePlus_Clinica`).
3. Todas as suítes `TS_UI_*`, testes `TF_*`, Page Objects (`Scr/Pages/*Page.cs`) e Helpers (`Scr/Helpers/*`) serão carregados automaticamente nas abas **Dashboard**, **Suítes e Estrutura** e **Editor**.
