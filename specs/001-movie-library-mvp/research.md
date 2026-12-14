# Research: MovieList Personal Movie Library (MVP)

**Feature**: [spec.md](spec.md) | **Plan**: [plan.md](plan.md)

All technical unknowns were resolved. Technology choices for backend, frontend, and database are fixed by the [constitution](../../.specify/memory/constitution.md).

## 1. Backend framework

- **Decision**: ASP.NET Core Web API on .NET 10 LTS (`net10.0`), SDK 10.0.403. All EF Core and Npgsql packages are pinned to 10.x.
- **Rationale**: Mandated by the constitution (Technology and Quality Constraints). Pinning to 10.x avoids NU1202 and version mismatch warnings.
- **Alternatives considered**: None; constitution requires this stack.

## 2. Frontend framework

- **Decision**: React with TypeScript, built as a single-page application with Vite.
- **Rationale**: Mandated by the constitution. A single-page app is sufficient: no public SEO pages and no server rendering requirement exist in the spec.
- **Alternatives considered**: Next.js (rejected: server rendering adds complexity with no requirement behind it).

## 3. Database and data access

- **Decision**: PostgreSQL with Entity Framework Core and the Npgsql provider. Schema changes use `dotnet ef migrations add`.
- **Rationale**: PostgreSQL is mandated. EF Core gives migrations and LINQ; partial unique indexes and `NULLS LAST` ordering are supported by PostgreSQL and are needed by the spec.
- **Alternatives considered**: Dapper (rejected: more hand-written SQL and migration tooling needed); repository abstraction over EF Core (rejected: YAGNI, constitution Principle V).

## 4. TMDB access

- **Decision**: The backend proxies all TMDB requests. The frontend never calls TMDB's API directly. The TMDB read access token is stored in environment configuration or user secrets on the server, never in the repository.
- **Rationale**: Constitution requires TMDB credentials to stay out of the repository and the frontend. A backend proxy also lets the library store TMDB metadata snapshots (FR-036, FR-037).
- **Alternatives considered**: Direct browser calls to TMDB (rejected: exposes credentials to the frontend).

## 5. TMDB endpoints used

- **Decision**: `GET /search/movie` (title search with `page`) and `GET /movie/{movie_id}` (details). Authentication uses the TMDB read access token as a Bearer header.
- **Rationale**: These endpoints provide every field the spec requires (title, original title, release date, poster path, overview, genres, runtime, vote average, TMDB ID).
- **Alternatives considered**: API key as a query parameter (rejected: the token is safer as a header and keeps keys out of logs). The exact authentication method must be verified against the official documentation at https://developer.themoviedb.org/docs/getting-started during implementation.

## 6. Poster images and attribution

- **Decision**: Store `poster_path` only. The frontend builds image URLs from TMDB's image base URL and displays a TMDB attribution notice on every page.
- **Rationale**: Satisfies the constitution's attribution and image guideline rule without downloading or caching images (YAGNI for MVP).
- **Alternatives considered**: Server-side image caching (rejected: extra storage and complexity with no requirement behind it).

## 7. Duplicate detection

- **Decision**: Two PostgreSQL unique indexes enforce the rules: a unique index on `tmdb_id` (where not null), and a unique index on `(normalized_title, release_year)` (where `release_year` is not null). The application checks first to return a clear 409 message; the database index guarantees correctness under concurrent requests.
- **Rationale**: FR-014 and FR-015 must hold even with concurrent requests. Application checks alone would allow races.
- **Normalization**: lowercase, trim, collapse internal whitespace. Applied to the TMDB `title` field and to user-entered titles.
- **Alternatives considered**: Application-level check only (rejected: race condition).

## 8. Filtering, search, and sorting location

- **Decision**: Library search, status filter, and sorting are performed by the backend in SQL.
- **Rationale**: One place for rules (NULLS LAST, date-added tie-break, title tie-break for rating sort with no rated movies) that is covered by unit tests with EF Core InMemory data. Database ordering is not verified automatically. Library size is bounded (up to 500 movies, SC-005), so no pagination is applied to the library list.
- **Alternatives considered**: Client-side filtering on a full list (rejected: duplicates the sort rules in two places).

## 9. Search pagination

- **Decision**: The backend forwards TMDB's `page` parameter. The frontend requests page 1 first and loads the next page on "Load more" (20 results per page, as the spec requires).
- **Rationale**: Matches FR-004 and avoids loading unnecessary results.

## 10. Error format

- **Decision**: RFC 7807 Problem Details (`application/problem+json`) for all error responses.
- **Rationale**: Constitution Principle II requires errors reported separately from normal output and machine-parseable. Built into ASP.NET Core.

## 11. Testing approach

- **Decision**:
  - Backend unit tests: xUnit.
  - Backend unit tests: xUnit with mocks and the EF Core InMemory provider; no database and no Docker.
  - Frontend tests: Vitest with React Testing Library.
- **Rationale**: Constitution Principle III (test-first) and Principle IV v2.0.0 (unit tests only, by product owner decision). Database-level rules (partial unique indexes, `NULLS LAST` ordering) are not verified automatically; this risk is accepted and they are checked manually before release.
- **Alternatives considered**: Real PostgreSQL through Testcontainers (rejected by product owner: requires Docker and a database for tests).

## 12. Logging

- **Decision**: Built-in `ILogger` with structured message templates; no third-party logging library.
- **Rationale**: Constitution Principle V requires structured logs; the built-in logger satisfies this without a new dependency.

## 13. Frontend state and HTTP

- **Decision**: Plain `fetch` wrapped in a small API client module; React state with hooks. No state-management or data-fetching library. Routing uses `react-router-dom` (v7).
- **Rationale**: The app has a few screens and no shared cache requirements (YAGNI), so no data-fetching library. Routing needs parameterized paths (`/tmdb/:tmdbId`, `/library/:id`); `react-router-dom` is the standard React routing library, and a hand-written router would be more code to maintain than one dependency.

## 14. Language

- **Decision**: English-only user interface (spec FR-043). Code, comments, and artifacts are in English.
- **Rationale**: Clarification recorded in spec.md.
