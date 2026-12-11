# Quickstart: MovieList Personal Movie Library (MVP)

**Feature**: [spec.md](spec.md) | **Plan**: [plan.md](plan.md) | **API**: [contracts/library-api.yaml](contracts/library-api.yaml)

This guide validates the feature end-to-end once it is implemented. It describes what to run and what to expect; it does not contain implementation code.

## Prerequisites

- .NET SDK (current LTS, as set in the plan).
- Node.js LTS with npm.
- PostgreSQL 16 or later, reachable from the development machine, or Docker for the test database (Testcontainers).
- A TMDB read access token. Store it in user secrets or environment configuration on the server only. Never place it in the repository or the frontend.
- The EF Core tools (`dotnet tool install --global dotnet-ef`).

## Setup

1. Restore backend and frontend dependencies.
2. Set the TMDB token and the PostgreSQL connection string through user secrets or environment variables.
3. Apply database migrations with `dotnet ef database update`.
4. Start the backend API and the frontend development server.

## Automated validation

1. Run backend unit and integration tests, including contract tests against `contracts/library-api.yaml` and database tests on PostgreSQL. Docker must be running for Testcontainers.
2. Run frontend tests (Vitest).
3. Expected: all tests pass. No test may be skipped to make the suite pass.

## Manual validation scenarios

### Scenario 1: Add a TMDB movie (User Story 1)

1. Search for a known title. Expected: results show title, year, poster, overview, and rating where available; attribution notice visible.
2. Search with only spaces. Expected: rejected with a message; no request reaches TMDB (check backend logs).
3. Open a result and add it. Expected: appears in the library with status Want to Watch.
4. Add the same result again. Expected: 409 response shown as "already in the library"; no second row.

### Scenario 2: Status and rating rules (User Story 2)

1. Try to rate a Want to Watch movie. Expected: rejected with a message.
2. Change the movie to Watched, rate it 8. Expected: rating saved.
3. Enter 0, 11, or 7.5. Expected: rejected; previous rating kept.
4. Change the movie back to Want to Watch. Expected: rating removed.

### Scenario 3: Manual entry and duplicates (User Stories 4 and 5)

1. Stop TMDB access (for example, set an invalid token in a test environment). Add a movie manually with title and year. Expected: saved as Want to Watch, marked manual.
2. Add a manual movie with a title that matches an existing TMDB movie in a different letter case and with extra spaces, and the same year. Expected: 409; no duplicate.
3. Edit the title of a manual movie. Expected: saved; editing a TMDB movie's title is rejected.

### Scenario 4: Library browsing (User Story 3)

1. With TMDB unavailable, search, filter, and sort the library. Expected: all work; no TMDB errors.
2. Sort by personal rating. Expected: unrated movies at the end.
3. Sort by year. Expected: movies without a year at the end.

### Scenario 5: Statistics and removal (User Stories 6 and 7)

1. Open the main page. Expected: totals and average match the library (average to one decimal; "not available" when no rated watched movies).
2. Remove a movie and cancel the confirmation. Expected: movie stays.
3. Remove a movie and confirm. Expected: movie disappears; TMDB is unaffected.

## Done when

- All automated tests pass.
- All manual scenarios match the expected results.
- The TMDB attribution notice is visible on pages that show TMDB data.
