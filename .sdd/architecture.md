---
type: Architecture
title: "Architecture - Projeto Everest"
description: "As-built and target system architecture, components, flows, and data stores."
status: "stable"
read_budget_bytes: 40960
generated: { by: "agentic-sdd/4.0.0", at: "2026-12-08T12:50:44Z" }
tags: []
---

# Architecture (as built)

Keep under ~150 lines (`<= 40 KB` at `.sdd/architecture.md`). Update only the
parts a change touched.

## Purpose

What this system does and for whom. 2-4 lines.

## Components

Component | Path  | Responsibility
--------- | ----- | --------------
...       | `...` | ...

## Flows

```mermaid
flowchart LR
  A[Input] --> B[Component] --> C[Output]
```

## Data stores and external systems

Name | Type | Owned by | Notes
---- | ---- | -------- | -----

## How to build, test and run

-   Build: `...`
-   Test: `...`
-   Run: `...`

## Known constraints

Invariants and limits that every change must respect (or links to
`.sdd/specs/`).
