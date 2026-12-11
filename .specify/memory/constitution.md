# MovieList Constitution

## Core Principles

### I. Modular Features
Every feature MUST be implemented as a self-contained module with a single, clear purpose. Modules MUST be independently testable and documented. Modules with no purpose beyond organization MUST NOT be created.

### II. Explicit Interfaces
Every module MUST expose its behavior through a documented interface (API, CLI, or UI contract). Inputs and outputs MUST be machine-parseable. Errors MUST be reported separately from normal output. Structured (JSON) output MUST be available wherever a module produces data for other tools.

### III. Test-First (NON-NEGOTIABLE)
Tests MUST be written and approved before implementation begins. Tests MUST fail before the implementation exists and MUST pass after it is complete. The Red-Green-Refactor cycle MUST be followed for all feature code.

### IV. Integration Testing
Integration tests MUST cover: new module interface contracts, changes to existing interfaces or data schemas, communication between modules, and shared data models. Unit tests alone MUST NOT satisfy these areas.

### V. Simplicity and Observability
The simplest design that satisfies the current requirement MUST be chosen (YAGNI). Abstractions MUST NOT be added without a present need. Errors and significant events MUST be logged in a structured form.

## Technology and Quality Constraints

- Technology stack: TODO(TECH_STACK): not yet defined; MUST be recorded in the first approved feature plan.
- Every new dependency MUST be justified in the feature plan that introduces it.
- Secrets and credentials MUST NOT be committed to the repository.

## Development Workflow and Review Process

- Each feature MUST follow the order: specify, plan, tasks, implement.
- Every plan MUST include a Constitution Check confirming compliance with all principles.
- Changes MUST NOT be merged while tests are failing.
- Reviews MUST verify compliance with these principles before approval.

## Governance

- This constitution supersedes all other development practices.
- Amendments MUST be recorded in this file with an updated Sync Impact Report and version line.
- Versioning follows semantic rules: MAJOR for removed or incompatible principle changes; MINOR for new principles, sections, or materially expanded guidance; PATCH for wording and clarification changes.
- Any complexity beyond these principles MUST be justified in the feature plan.
- Runtime development guidance is provided by the Spec Kit skills in .github/skills/.

**Version**: 1.0.0 | **Ratified**: 2026-12-11 | **Last Amended**: 2026-12-11
