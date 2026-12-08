# AGENTS.md — Repository Engineering Contract

## 1. Build, Test & Lint Commands

-   **Build:** `dotnet build careplus-workshop-lab-main/careplus-workshop-lab-main/careplus-clinica-app/CarePlus.Clinica.sln`
-   **Test:** `dotnet test careplus-workshop-lab-main/careplus-workshop-lab-main/careplus-clinica-app/CarePlus.Clinica.sln`
-   **Lint:** `dotnet format careplus-workshop-lab-main/careplus-workshop-lab-main/careplus-clinica-app/CarePlus.Clinica.sln --verify-no-changes`
-   Commands must be portable (no machine-specific absolute paths); if a tool
    must be on `PATH`, state the requirement (e.g. `Terraform >= 1.9`).
-   **Documentation & Code Language:**
    `Docs in Portuguese, code identifiers in English`

<!-- sdd:repo-map:start (managed by /agentic-sdd close; edit outside these markers) -->

## Repository Map

Path             | Purpose
:--------------- | :----------------------------------------------------
`<dir-or-file>/` | `<what lives here, one line>`
`.sdd/`          | Spec-Driven Development bundle (specs, ADRs, changes)

<!-- sdd:repo-map:end -->
<!-- sdd:architecture:start (managed by /agentic-sdd close) -->

## Architecture at a Glance

-   `<runtime / platform / key services in 3-6 bullets>`
-   Details, diagrams and data flows:
    [`.sdd/architecture.md`](.sdd/architecture.md) · capability specs:
    `.sdd/specs/`. <!-- sdd:architecture:end -->

<!-- sdd:invariants:start (managed by /agentic-sdd close) -->

## Project Invariants

-   `<rules introduced by closed changes that the next change must respect,
    citing the ADR/spec>` <!-- sdd:invariants:end -->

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
