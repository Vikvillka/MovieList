# Implementation Plan: MovieList Personal Movie Library (MVP)

**Branch**: `001-movie-library-mvp` | **Date**: 2026-12-11 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/001-movie-library-mvp/spec.md`

## Summary

A single-user web application for a personal movie library. Users search TMDB, add movies (or enter them manually when TMDB has no match or is unavailable), set status Want to Watch or Watched, rate watched movies 1 to 10, add notes, search, filter, sort, and view statistics. The ASP.NET Core backend proxies TMDB, stores library data and TMDB metadata snapshots in PostgreSQL, and enforces all business rules. The React and TypeScript frontend calls only the backend. Technical decisions are in [research.md](research.md); entities in [data-model.md](data-model.md); API in [contracts/library-api.yaml](contracts/library-api.yaml).

## Technical Context

**Language/Version**: C# on the current .NET LTS release (backend); TypeScript 5 with React (frontend)

**Primary Dependencies**: ASP.NET Core Web API, Entity Framework Core with the Npgsql provider (backend); React, Vite (frontend)

**Storage**: PostgreSQL 16 or later

**Testing**: xUnit unit tests with mocks and EF Core InMemory data for backend (no database, no Docker); Vitest with React Testing Library for frontend

**Target Platform**: Single self-hosted backend server (Windows or Linux); modern evergreen web browsers for the frontend

**Project Type**: Web application (ASP.NET Core API and React single-page frontend)

**Performance Goals**: Library search, filter, and sort results within 1 second for up to 500 movies (SC-005); TMDB-dependent actions limited by TMDB response time

**Constraints**: TMDB credentials stay on the server; library works when TMDB is unavailable (FR-037); UI is English only (FR-043); no authentication (single user)

**Scale/Scope**: One user, up to 500 library movies; about 4 screens (search, details, library, statistics on the main page)

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Gate | Status | Evidence |
|------|--------|----------|
| I. Modular Features | PASS | Two modules with distinct purposes: Tmdb (external proxy) and Library (rules and storage). No module without purpose. |
| II. Explicit Interfaces | PASS | Documented REST contract in contracts/library-api.yaml; RFC 7807 errors separate from data. |
| III. Test-First | PASS (process) | Tests are written and failing before implementation; enforced in tasks.md. |
| IV. Unit Testing Only (v2.0.0) | PASS | Unit tests with mocks and in-memory data cover endpoints, services, ordering, and duplicates. No database or Docker. Database constraints are checked manually. |
| V. Simplicity and Observability | PASS | No CQRS, MediatR, or repository layer; built-in ILogger with structured templates. |
| Technology constraints | PASS | ASP.NET Core, React with TypeScript, PostgreSQL; no microservices; new dependencies justified in research.md. |
| Secrets | PASS | TMDB token read on the server only. |
| Product scope and data boundaries | PASS | Single user, no authentication; TMDB primary with user-entered exception marked; TMDB snapshots stored; personal data separate from TMDB rating; attribution in UI. |
| Development workflow | PASS | Spec clarified (session 2026-12-11) before planning; acceptance criteria testable. |

**Post-design re-check**: PASS. No violations were found during design; Complexity Tracking is empty.

## Project Structure

### Documentation (this feature)

```text
specs/001-movie-library-mvp/
├── plan.md              # This file (/speckit-plan command output)
├── research.md          # Phase 0 output (/speckit-plan command)
├── data-model.md        # Phase 1 output (/speckit-plan command)
├── quickstart.md        # Phase 1 output (/speckit-plan command)
├── contracts/           # Phase 1 output (/speckit-plan command)
└── tasks.md             # Phase 2 output (/speckit-tasks command - NOT created by /speckit-plan)
```

### Source Code (repository root)
```text
backend/
├── src/
│   └── MovieList.Api/
│       ├── Program.cs
│       ├── Modules/
│       │   ├── Tmdb/          # TMDB search and details proxy (client, DTOs, endpoints)
│       │   └── Library/       # Library entries, rules, duplicates, statistics, endpoints
│       └── Infrastructure/    # EF Core DbContext, migrations, configuration, logging
└── tests/
    └── MovieList.UnitTests/          # Normalization, status, rating, and sort rules; mocks and EF Core InMemory data

frontend/
├── src/
│   ├── api/               # Fetch-based client for contracts/library-api.yaml
│   ├── features/
│   │   ├── search/        # TMDB search, details, manual add form
│   │   ├── library/       # List, filter, search, sort, details, note, removal
│   │   └── stats/         # Main page statistics
│   └── shared/            # TMDB attribution notice, shared components
└── tests/
```

**Structure Decision**: Web application with two modules in the backend (Tmdb, Library), following constitution Principle I. A single backend project is used because the MVP has one deployable unit and no microservices are allowed. The frontend is a separate project in `frontend/` that talks only to the backend API.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

No violations. No complexity justification is required.
