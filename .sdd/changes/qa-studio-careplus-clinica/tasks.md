# Implementation Tasks (DAG): Suite de Testes Automatizados CarePlus Clinica no padrao V2_QAStudioCP

Execute via the **Topological Wave Scheduler** in `references/phase-build.md`.

## 1. Execution Graph (DAG) & Wave Schedule

```mermaid
flowchart TD
    subgraph W1["Wave 1: Foundation"]
        T1["T1: <Short foundation task title>"]
    end
    subgraph W2["Wave 2: Parallel Tiers"]
        T2["T2: <Parallel tier A title>"]
        T3["T3: <Parallel tier B title>"]
    end
    subgraph W3["Wave 3: Integration"]
        T4["T4: <Integration task title>"]
    end
    T1 --> T2
    T1 --> T3
    T2 --> T4
    T3 --> T4
```

Wave                        | Parallelizable Nodes | Prerequisite Nodes (`Depends on`) | Wave Barrier Verification
:-------------------------- | :------------------- | :-------------------------------- | :------------------------
**Wave 1 (Foundation)**     | `T1`                 | `none`                            | `<test_cmd>`
**Wave 2 (Parallel Tiers)** | `T2`, `T3`           | `T1`                              | `<test_cmd>`
**Wave 3 (Integration)**    | `T4`                 | `T2`, `T3`                        | `<test_cmd>`

## 2. Task Nodes

### Wave 1 - Foundation

-   [ ] **T1: `<Short foundation task title>`**

    -   **Depends on:** `none`
    -   **AC:** `AC1`
    -   **Files:** `<path/to/foundation_file>`, `<path/to/foundation_test>`
    -   **Sources:** `none` (or `[^src-NN]` citations defined in `intent.md`)
    -   **Standards:** `none`
    -   **Skills:** `tdd-and-debugging.md`
    -   **RED:** Write failing test `<TestName>` in `<path/to/foundation_test>`.
    -   **GREEN:** Implement genuine production logic in
        `<path/to/foundation_file>`.
    -   **REFACTOR:** Tighten types, error handling, and structure.
    -   **VERIFY:** `<scoped_test_cmd> <path/to/foundation_test>`
