<!--
Sync Impact Report
Version change: 1.2.0 -> 2.0.0 (MAJOR: Principle IV materially changed)
Modified principles: IV. Integration Testing (integration tests with a real database and Docker removed; unit tests with mocks and in-memory data only)
Follow-up: specs/001-movie-library-mvp/* and plan.md updated to unit-only testing; IntegrationTests project removed.
-->

# MovieList Constitution

## Core Principles

### I. Modular Features
Every feature MUST be implemented as a self-contained module with a single, clear purpose. Modules MUST be independently testable and documented. Modules with no purpose beyond organization MUST NOT be created.

### II. Explicit Interfaces
Every module MUST expose its behavior through a documented interface (API, CLI, or UI contract). Inputs and outputs MUST be machine-parseable. Errors MUST be reported separately from normal output. Structured (JSON) output MUST be available wherever a module produces data for other tools.

### III. Test-First (NON-NEGOTIABLE)
Tests MUST be written and approved before implementation begins. Tests MUST fail before the implementation exists and MUST pass after it is complete. The Red-Green-Refactor cycle MUST be followed for all feature code.

### IV. Unit Testing Only
All automated tests MUST be unit tests. Tests MUST NOT require a real database, Docker, or a running external service; dependencies MUST be replaced by mocks, fakes, or in-memory data. Database-level rules (constraints, indexes, collation-dependent ordering) are not verified by automated tests and MUST be checked manually before release.

### V. Simplicity and Observability
The simplest design that satisfies the current requirement MUST be chosen (YAGNI). Abstractions MUST NOT be added without a present need. Errors and significant events MUST be logged in a structured form.

## Technology and Quality Constraints

- Backend MUST be implemented with ASP.NET Core Web API (.NET).
- Frontend MUST be implemented with React and TypeScript.
- Persistent data MUST be stored in PostgreSQL.
- Microservices MUST NOT be introduced.
- Every new dependency MUST be justified in the feature plan that introduces it.
- Secrets and credentials, including TMDB API credentials, MUST NOT be committed to the repository or exposed to the frontend.

## Product Scope and Data Boundaries

- The MVP is a single-user application; authentication, registration, roles, and multiple user libraries MUST NOT be implemented.
- TMDB MUST be the primary external movie metadata provider. Users MAY enter movies manually when TMDB has no match or is unavailable; such records MUST be marked as user-entered and MUST NOT be sourced from any other external provider.
- The application MUST store enough TMDB metadata to display library items when TMDB is unavailable.
- Personal data (watching status, personal ratings) MUST remain separate from TMDB data, including TMDB ratings.
- TMDB attribution, branding, and image guidelines MUST be followed.
- Features excluded from the MVP scope MUST NOT be implemented unless explicitly requested and the specification is updated.

## Development Workflow and Review Process

- Each feature MUST follow the order: specify, plan, tasks, implement.
- Specifications MUST NOT invent business rules; ambiguities MUST be raised with the user before planning.
- Acceptance criteria MUST be specific and testable before planning begins.
- Every plan MUST include a Constitution Check confirming compliance with all principles.
- Changes MUST NOT be merged while tests are failing.
- Reviews MUST verify compliance with these principles before approval.

## Governance

- This constitution supersedes all other development practices.
- Amendments MUST be recorded in this file with an updated Sync Impact Report and version line.
- Versioning follows semantic rules: MAJOR for removed or incompatible principle changes; MINOR for new principles, sections, or materially expanded guidance; PATCH for wording and clarification changes.
- Any complexity beyond these principles MUST be justified in the feature plan.
- Runtime development guidance is provided by the Spec Kit skills in .github/skills/.

**Version**: 2.0.0 | **Ratified**: 2026-12-11 | **Last Amended**: 2026-12-14
