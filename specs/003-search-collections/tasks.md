# Tasks: Search Page Collections

**Input**: [spec.md](spec.md), [plan.md](plan.md), [contracts/collections-api.md](contracts/collections-api.md)

**Tests**: REQUIRED and written first (Constitution III, IV).

## Phase 1: Backend (User Story 1)

- [X] T001 [P] [US1] Tests in `backend/tests/MovieList.UnitTests/Tmdb/TmdbCollectionEndpointTests.cs`: unknown key returns 404 with zero TMDB calls; known key returns up to 20 results with `inLibrary` set for movies in the library; TMDB failure returns 503 (FR-007)
- [X] T002 [P] [US1] Tests in `backend/tests/MovieList.UnitTests/Tmdb/TmdbClientRequestTests.cs`: Top Rated, New Releases, and a genre collection request the expected TMDB paths and none contains "adult" (FR-008)
- [X] T003 [US1] Implement `TmdbCollections.cs`, `ITmdbClient.GetCollectionAsync`, `TmdbClient` support, `TmdbCollectionDto`, and `GET /api/tmdb/collections/{key}` in `TmdbEndpoints.cs`; update `FakeTmdbClient` (depends on T001, T002)

## Phase 2: Frontend (User Story 1)

- [X] T004 [P] [US1] Tests `frontend/tests/features/search/CollectionRow.test.tsx`: title and up to 20 cards; loading state; per-row error with "Try again" that reloads; empty message; arrow buttons scroll the row (FR-003 to FR-005)
- [X] T005 [P] [US1] Update `frontend/tests/features/search/SearchPage.test.tsx`: rows (all nine titles, in order) shown before any search; hidden after a search; shown again when the field is cleared; no TMDB collection call for library pages (FR-001, FR-002)
- [X] T006 [US1] Add `getCollection` to `frontend/src/api/tmdbApi.ts`; implement `collections.ts`, `CollectionRow.tsx`, `CollectionRows.tsx`, and `Collections.css` (depends on T004)
- [X] T007 [US1] Add `onClear` to `SearchForm.tsx` and show the rows in `SearchPage.tsx` when no search is active (depends on T005, T006)

## Phase 3: Verification

- [X] T008 Run `dotnet test backend/MovieList.sln`, and in `frontend` run `npm test`, `npx tsc -b --noEmit`, `npx oxlint`, `npx vite build`
- [ ] T009 Manual check at 1280, 768, and 360 px: rows scroll sideways, no page overflow, add from a row works, a row error does not affect other rows
