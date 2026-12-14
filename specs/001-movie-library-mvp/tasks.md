# Tasks: MovieList Personal Movie Library (MVP)

**Input**: Design documents from `/specs/001-movie-library-mvp/`

**Prerequisites**: [plan.md](plan.md) (required), [spec.md](spec.md) (required for user stories), [research.md](research.md), [data-model.md](data-model.md), [contracts/library-api.yaml](contracts/library-api.yaml), [quickstart.md](quickstart.md)

**Tests**: REQUIRED. Constitution Principle III (Test-First, NON-NEGOTIABLE) and Principle IV (Unit Testing Only, v2.0.0) apply. No test may need a database or Docker. Within each story, test tasks MUST be written first and MUST fail before the implementation tasks run.

**Organization**: Tasks are grouped by user story so each story can be implemented and tested independently.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: User story label (US1 to US7); used only in user story phases
- Field citations use the form `data-model.md` `LibraryMovie.<column>` (column names as in data-model.md)

## Path Conventions

- Backend: `backend/src/MovieList.Api/`, tests in `backend/tests/MovieList.UnitTests/`
- Backend tests are unit tests only (constitution v2.0.0). Any task that names `backend/tests/MovieList.IntegrationTests/` is implemented in `backend/tests/MovieList.UnitTests/` with the same sub-folder and file name, using mocks or EF Core InMemory data. "Contract" or "integration" wording means testing endpoint or service behavior without a database or real TMDB.
- Frontend: `frontend/src/`, tests in `frontend/tests/`

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and tooling

- [x] T001 Create backend solution `backend/MovieList.sln` with the API project `backend/src/MovieList.Api/MovieList.Api.csproj` (ASP.NET Core Web API on the current .NET LTS per research.md §1) and test project `backend/tests/MovieList.UnitTests/MovieList.UnitTests.csproj`
- [x] T002 Create the React and TypeScript Vite project in `frontend/` with `frontend/package.json`, `frontend/tsconfig.json`, `frontend/index.html`, and `frontend/src/main.tsx`
- [x] T003 [P] Add `Npgsql.EntityFrameworkCore.PostgreSQL` and `Microsoft.EntityFrameworkCore.Design` packages to `backend/src/MovieList.Api/MovieList.Api.csproj`
- [x] T004 [P] Add `xunit` to `backend/tests/MovieList.UnitTests/MovieList.UnitTests.csproj` (integration test project and its packages removed per constitution v2.0.0)
- [x] T005 [P] Install Vitest, `@testing-library/react`, `@testing-library/user-event`, `@testing-library/jest-dom`, and `jsdom` in `frontend/package.json`; configure Vitest in `frontend/vite.config.ts` and create `frontend/tests/setup.ts`
- [x] T006 [P] Create `backend/src/MovieList.Api/appsettings.json` with a `Tmdb` section containing `BaseUrl` and `TimeoutSeconds` only (no token value), and add ignore rules for `appsettings.Development.json`, `.env*`, and `secrets.json` to `.gitignore` (constitution: secrets never committed)

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Shared infrastructure that MUST be complete before any user story

**CRITICAL**: No user story work can begin until this phase is complete

- [x] T007 Create `backend/src/MovieList.Api/Program.cs` with JSON options, RFC 7807 ProblemDetails for all errors and unhandled exceptions (research.md §10), built-in ILogger configuration
- [x] T008 [P] Write failing unit tests for title normalization in `backend/tests/MovieList.UnitTests/Library/TitleNormalizerTests.cs`: lowercase, trim, collapse internal whitespace (`data-model.md` `LibraryMovie.normalized_title`; research.md §7)
- [x] T009 Implement `TitleNormalizer` in `backend/src/MovieList.Api/Modules/Library/TitleNormalizer.cs` so T008 passes
- [x] T010 Create the `LibraryMovie` entity in `backend/src/MovieList.Api/Modules/Library/LibraryMovie.cs` with properties for every column in `data-model.md` `LibraryMovie.id`, `LibraryMovie.source`, `LibraryMovie.tmdb_id`, `LibraryMovie.title`, `LibraryMovie.original_title`, `LibraryMovie.normalized_title`, `LibraryMovie.release_year`, `LibraryMovie.poster_path`, `LibraryMovie.overview`, `LibraryMovie.genres`, `LibraryMovie.runtime_minutes`, `LibraryMovie.tmdb_rating`, `LibraryMovie.status`, `LibraryMovie.personal_rating`, `LibraryMovie.personal_note`, `LibraryMovie.date_added`
- [x] T011 Create `AppDbContext` with `DbSet<LibraryMovie>` in `backend/src/MovieList.Api/Infrastructure/AppDbContext.cs` and register it with the Npgsql provider in `backend/src/MovieList.Api/Program.cs`
- [x] T012 Create `backend/src/MovieList.Api/Infrastructure/LibraryMovieConfiguration.cs` mapping table `library_movies` and the column types from `data-model.md` `LibraryMovie.id`, `LibraryMovie.source`, `LibraryMovie.tmdb_id`, `LibraryMovie.title`, `LibraryMovie.original_title`, `LibraryMovie.normalized_title`, `LibraryMovie.release_year`, `LibraryMovie.poster_path`, `LibraryMovie.overview`, `LibraryMovie.genres`, `LibraryMovie.runtime_minutes`, `LibraryMovie.tmdb_rating`, `LibraryMovie.status`, `LibraryMovie.personal_rating`, `LibraryMovie.personal_note`, `LibraryMovie.date_added`; plus the check constraints, the partial unique indexes `ux_library_movies_tmdb_id` and `ux_library_movies_title_year`, and index `ix_library_movies_status` from data-model.md "Constraints and indexes"
- [x] T013 Generate the initial migration with `dotnet ef migrations add InitialLibrary --project backend/src/MovieList.Api` into `backend/src/MovieList.Api/Infrastructure/Migrations/` (depends on T012; do not hand-author migration files)
- [x] T014 Create the in-memory test helper `backend/tests/MovieList.UnitTests/Infrastructure/InMemoryAppDbContextFactory.cs` (`AppDbContext` on the EF Core InMemory provider) and the fake TMDB `HttpMessageHandler` in `backend/tests/MovieList.UnitTests/Infrastructure/FakeTmdbHandler.cs` that counts calls (depends on T013)
- [x] T015 [P] Write failing tests for the API client in `frontend/tests/api/apiClient.test.ts`: JSON success parsing; RFC 7807 ProblemDetails parsed into an `ApiError` with `status` and `detail`; network failure mapped to an `ApiError`
- [x] T016 [P] Implement the fetch wrapper in `frontend/src/api/apiClient.ts` and the `ApiError` type so T015 passes
- [x] T017 [P] Write failing tests in `frontend/tests/App.test.tsx`: routes for search, library, main page, and movie details exist; the TMDB attribution notice is rendered on every page (FR-040)
- [x] T018 Implement the app shell in `frontend/src/App.tsx` (routes `/`, `/search`, `/tmdb/:tmdbId`, `/library`, `/library/:id`), navigation, and `frontend/src/shared/TmdbAttribution.tsx` so T017 passes (depends on T016)

**Checkpoint**: Foundation ready. User story work can begin.

---

## Phase 3: User Story 1 - Add a TMDB movie to the library (Priority: P1) MVP

**Goal**: Search TMDB, view details, and add a movie with status Want to Watch.

**Independent Test**: Search for a known title, open a result, add it, and verify it appears in the library with status Want to Watch (spec US1).

### Tests for User Story 1 (write first, must fail)

- [ ] T019 [P] [US1] Contract test for `GET /api/tmdb/search` in `backend/tests/MovieList.IntegrationTests/Tmdb/TmdbSearchEndpointTests.cs`: 400 for empty or whitespace-only query with zero TMDB calls (FR-002); 200 with page, totalPages, and up to 20 results; 503 ProblemDetails when TMDB fails (FR-038); contract `/tmdb/search`
- [ ] T020 [P] [US1] Contract test for `GET /api/tmdb/movies/{tmdbId}` in `backend/tests/MovieList.IntegrationTests/Tmdb/TmdbDetailsEndpointTests.cs`: 200 with genres and runtimeMinutes; 404 for unknown id; 503 on timeout; contract `/tmdb/movies/{tmdbId}`
- [ ] T021 [P] [US1] Unit tests for TMDB mapping in `backend/tests/MovieList.UnitTests/Tmdb/TmdbMovieMapperTests.cs`: missing poster yields null `LibraryMovie.poster_path`; blank overview yields null `LibraryMovie.overview`; missing or invalid release date yields null `LibraryMovie.release_year` (FR-006); TMDB vote average stored as `LibraryMovie.tmdb_rating` in 0.0 to 10.0
- [ ] T022 [P] [US1] Contract test for `POST /api/library` (TMDB add) in `backend/tests/MovieList.IntegrationTests/Library/AddTmdbMovieTests.cs`: 201 with source tmdb, tmdbId set, status want_to_watch (`LibraryMovie.source`, `LibraryMovie.tmdb_id`, `LibraryMovie.status`); 404 for unknown TMDB id; 503 when TMDB is unavailable
- [ ] T023 [P] [US1] Frontend test `frontend/tests/features/search/SearchForm.test.tsx`: whitespace-only query shows a validation message and does not call the API (FR-002); empty results show an empty-results message
- [ ] T024 [P] [US1] Frontend test `frontend/tests/features/search/SearchResultCard.test.tsx`: placeholder poster when missing; overview block omitted when blank; year omitted when missing; rating omitted when missing (FR-003, FR-006)

### Implementation for User Story 1

- [ ] T025 [P] [US1] Create `TmdbOptions` in `backend/src/MovieList.Api/Modules/Tmdb/TmdbOptions.cs` bound to the `Tmdb` configuration section; the read access token comes from user secrets or environment variables only (research.md §4)
- [ ] T026 [US1] Implement `TmdbClient` in `backend/src/MovieList.Api/Modules/Tmdb/TmdbClient.cs` as a typed `HttpClient` calling `GET /search/movie` and `GET /movie/{movie_id}` with a Bearer header (research.md §5); timeouts and non-success responses throw `TmdbUnavailableException`; log failures with a structured ILogger template (depends on T025)
- [ ] T027 [US1] Implement `TmdbMovieMapper` in `backend/src/MovieList.Api/Modules/Tmdb/TmdbMovieMapper.cs` so T021 passes, covering `LibraryMovie.poster_path`, `LibraryMovie.overview`, `LibraryMovie.release_year`, and `LibraryMovie.tmdb_rating` (depends on T021)
- [ ] T028 [US1] Implement TMDB endpoints in `backend/src/MovieList.Api/Modules/Tmdb/TmdbEndpoints.cs`: search (trim query, reject empty or longer than 200 characters, `page` >= 1) and details; register them in `backend/src/MovieList.Api/Program.cs` (depends on T026, T027)
- [ ] T029 [US1] Implement `LibraryService.AddFromTmdbAsync` in `backend/src/MovieList.Api/Modules/Library/LibraryService.cs`: fetch details, set `LibraryMovie.source` to tmdb, `LibraryMovie.tmdb_id`, `LibraryMovie.normalized_title` (via T009), `LibraryMovie.status` to want_to_watch, and `LibraryMovie.date_added` in UTC (depends on T009, T010, T026)
- [ ] T030 [US1] Implement `POST /api/library` in `backend/src/MovieList.Api/Modules/Library/LibraryEndpoints.cs` returning 201, 404, and 503 ProblemDetails; register it in `backend/src/MovieList.Api/Program.cs` (depends on T029)
- [ ] T031 [P] [US1] Implement `frontend/src/api/tmdbApi.ts` (`searchMovies(query, page)`, `getMovie(tmdbId)`) and `frontend/src/api/libraryApi.ts` (`addTmdbMovie(tmdbId)`) on top of `apiClient.ts`
- [ ] T032 [P] [US1] Create `frontend/src/shared/posterUrl.ts` building TMDB image URLs from a constant base URL (the image base is not a secret)
- [ ] T033 [US1] Implement `frontend/src/features/search/SearchForm.tsx` and `frontend/src/features/search/SearchPage.tsx` with whitespace rejection, empty-results message, and a "Load more" control that requests the next page of 20 (FR-004) (depends on T031)
- [ ] T034 [US1] Implement `frontend/src/features/search/SearchResultCard.tsx` using `posterUrl.ts` with placeholder and omitted fields (FR-003, FR-006) (depends on T032)
- [ ] T035 [US1] Implement `frontend/src/features/search/TmdbMovieDetailsPage.tsx` showing TMDB details and an "Add to library" action; show an understandable error when TMDB is unavailable (FR-038) (depends on T031)

**Checkpoint**: User Story 1 is fully functional and testable independently (MVP).

---

## Phase 4: User Story 2 - Manage watching status and personal rating (Priority: P1)

**Goal**: Change status between Want to Watch and Watched; rate watched movies 1 to 10; clear rating when returning to Want to Watch.

**Independent Test**: Set a movie to Watched, assign a rating, return it to Want to Watch, and verify the rating is removed (spec US2).

### Tests for User Story 2 (write first, must fail)

- [ ] T036 [P] [US2] Unit tests for status and rating rules in `backend/tests/MovieList.UnitTests/Library/LibraryMovieRulesTests.cs`: rating rejected when resulting status is want_to_watch (`LibraryMovie.personal_rating`, `LibraryMovie.status`); rating outside 1 to 10 rejected; switching watched to want_to_watch clears rating (FR-021); switching to watched assigns no rating
- [ ] T037 [P] [US2] Contract test for `PATCH /api/library/{id}` status and rating in `backend/tests/MovieList.IntegrationTests/Library/UpdateStatusAndRatingTests.cs`: 400 when rating set on want_to_watch; 400 for 0, 11, 7.5, and text (FR-019); rating unchanged after a rejected value; 200 with rating removed after watched to want_to_watch; contract `/library/{id}` PATCH
- [ ] T038 [P] [US2] Unit test for personal rating rules in `backend/tests/MovieList.UnitTests/Library/PersonalRatingConstraintTests.cs`: service rejects `LibraryMovie.personal_rating` set while `LibraryMovie.status` is want_to_watch, and values outside 1 to 10 (the database CHECK constraint is checked manually, constitution v2.0.0)
- [ ] T039 [P] [US2] Frontend tests `frontend/tests/features/library/StatusControl.test.tsx` and `frontend/tests/features/library/RatingControl.test.tsx`: rating control shows "Ratings require the Watched status" for Want to Watch; invalid entries rejected with a message and previous value kept; clearing rating keeps status Watched (FR-018, US2 scenario 6)

### Implementation for User Story 2

- [ ] T040 [US2] Implement `LibraryMovieRules` in `backend/src/MovieList.Api/Modules/Library/LibraryMovieRules.cs` so T036 passes (`LibraryMovie.status`, `LibraryMovie.personal_rating`)
- [ ] T041 [US2] Implement the status and rating update in `LibraryService` and `PATCH /api/library/{id}` in `backend/src/MovieList.Api/Modules/Library/LibraryEndpoints.cs`; reject non-integer JSON values with 400 ProblemDetails (depends on T040)
- [ ] T042 [P] [US2] Implement `frontend/src/features/library/StatusControl.tsx` and `frontend/src/features/library/RatingControl.tsx` (whole numbers 1 to 10, validation message, clear action) and `updateLibraryMovie` in `frontend/src/api/libraryApi.ts` (depends on T039)

---

## Phase 5: User Story 3 - Browse, search, filter, and sort the library (Priority: P2)

**Goal**: Search, filter, and sort the library without any TMDB call.

**Independent Test**: Add movies with different statuses and ratings, combine search, filter, and sort, and verify the list (spec US3).

### Tests for User Story 3 (write first, must fail)

- [ ] T043 [P] [US3] Integration tests for search and filter in `backend/tests/MovieList.IntegrationTests/Library/LibraryListSearchTests.cs`: case-insensitive partial match on `LibraryMovie.title` and `LibraryMovie.original_title`; status filter All, want_to_watch, watched; combined search and filter (FR-027, FR-028)
- [ ] T044 [P] [US3] Integration tests for sorting in `backend/tests/MovieList.IntegrationTests/Library/LibraryListSortTests.cs`: each sort option from data-model.md "Sort keys"; `LibraryMovie.release_year` and `LibraryMovie.personal_rating` nulls last in both directions (FR-030); ties ordered by `LibraryMovie.date_added` newest first (FR-031)
- [ ] T045 [P] [US3] Integration test in `backend/tests/MovieList.IntegrationTests/Library/LibraryWithoutTmdbTests.cs`: TMDB fake fails on every call; `GET /api/library` with search, filter, and sort returns 200 and the fake records zero calls (FR-032, FR-037, SC-004)
- [ ] T046 [P] [US3] Frontend test `frontend/tests/features/library/LibraryPage.test.tsx`: search input, status filter, and sort select pass parameters to the API; no-matches message shown (US3 scenario 7); no TMDB API module is imported
- [ ] T047 [P] [US3] Integration test in `backend/tests/MovieList.IntegrationTests/Library/LibraryRatingFallbackSortTests.cs`: sorting by personal rating with no rated movies orders by title A-Z (spec edge case)

### Implementation for User Story 3

- [ ] T048 [US3] Implement `LibraryQuery` in `backend/src/MovieList.Api/Modules/Library/LibraryQuery.cs` with EF Core: case-insensitive partial match, status filter, and sort keys with `NULLS LAST` and `date_added` tie-break from data-model.md "Sort keys" (`LibraryMovie.release_year`, `LibraryMovie.personal_rating`, `LibraryMovie.date_added`) (depends on T043, T044)
- [ ] T049 [US3] Implement `GET /api/library` in `backend/src/MovieList.Api/Modules/Library/LibraryEndpoints.cs` with `status`, `q`, and `sort` validation (400 on unknown values) (depends on T048)
- [ ] T050 [P] [US3] Implement `listLibraryMovies` in `frontend/src/api/libraryApi.ts`
- [ ] T051 [US3] Implement `frontend/src/features/library/LibraryPage.tsx` and `frontend/src/features/library/LibraryFilters.tsx` (search, status, sort controls, no-matches message) (depends on T050)

---

## Phase 6: User Story 4 - Add a movie manually (Priority: P2)

**Goal**: Add a user-entered movie when TMDB has no match or is unavailable.

**Independent Test**: Simulate a search with no TMDB match, enter title and year, and verify the movie appears as user-entered with status Want to Watch (spec US4).

### Tests for User Story 4 (write first, must fail)

- [ ] T052 [P] [US4] Contract test for `POST /api/library/manual` in `backend/tests/MovieList.IntegrationTests/Library/AddManualMovieTests.cs`: 201 with source manual, tmdbId null, status want_to_watch (`LibraryMovie.source`, `LibraryMovie.status`); 400 when `LibraryMovie.title` or `LibraryMovie.release_year` is missing (FR-010); 400 for year outside 1880 to 2100; 201 when all optional fields are omitted
- [ ] T053 [P] [US4] Frontend test `frontend/tests/features/search/ManualAddForm.test.tsx`: save is blocked and missing title or year indicated; valid input submits; the manual path is offered when search returns no results and when TMDB is unavailable (US4 scenarios 1 to 3)

### Implementation for User Story 4

- [ ] T054 [US4] Create `ManualMovieInput` with validation in `backend/src/MovieList.Api/Modules/Library/ManualMovieInput.cs` (`LibraryMovie.title` 1 to 300 characters, `LibraryMovie.release_year` 1880 to 2100, `LibraryMovie.original_title` up to 300, `LibraryMovie.runtime_minutes` positive when present)
- [ ] T055 [US4] Implement `LibraryService.AddManualAsync` in `backend/src/MovieList.Api/Modules/Library/LibraryService.cs`: set `LibraryMovie.source` to manual, `LibraryMovie.tmdb_id` null, `LibraryMovie.normalized_title`, status want_to_watch, `LibraryMovie.date_added` (FR-011) (depends on T009, T054)
- [ ] T056 [US4] Implement `POST /api/library/manual` in `backend/src/MovieList.Api/Modules/Library/LibraryEndpoints.cs` (depends on T055)
- [ ] T057 [P] [US4] Implement `addManualMovie` in `frontend/src/api/libraryApi.ts` and `frontend/src/features/search/ManualAddForm.tsx`
- [ ] T058 [US4] Show the "Add manually" action in `frontend/src/features/search/SearchPage.tsx` when results are empty or TMDB is unavailable (depends on T057, T033)

---

## Phase 7: User Story 5 - Duplicate prevention (Priority: P2)

**Goal**: Prevent duplicates by TMDB ID and by normalized title plus release year across both sources.

**Independent Test**: Add a movie, then try to add it again through search and through manual entry; verify no duplicate is created (spec US5).

### Tests for User Story 5 (write first, must fail)

- [ ] T059 [P] [US5] Integration test in `backend/tests/MovieList.IntegrationTests/Library/DuplicateTmdbTests.cs`: second `POST /api/library` for the same tmdbId returns 409 with an explanatory detail and creates no row (FR-014, FR-016); search result for that id has `inLibrary` true (FR-015)
- [ ] T060 [P] [US5] Integration test in `backend/tests/MovieList.IntegrationTests/Library/DuplicateTitleYearTests.cs`: manual "  dune " with year 2021 after "Dune" 2021 returns 409 (FR-015 case and whitespace); TMDB add matching a manual movie's normalized title and year returns 409; manual add matching a TMDB movie returns 409 (cross-source, clarified)
- [ ] T061 [P] [US5] Integration test in `backend/tests/MovieList.IntegrationTests/Library/ConcurrentDuplicateTests.cs`: two parallel `POST /api/library` requests for the same TMDB id produce exactly one 201 and one 409 via the unique index (research.md §7)
- [ ] T062 [P] [US5] Frontend test `frontend/tests/features/search/DuplicateMessage.test.tsx`: a 409 response shows "This movie is already in your library" and no success state; search cards show an "In library" badge

### Implementation for User Story 5

- [ ] T063 [US5] Add pre-insert duplicate checks in `LibraryService` by `LibraryMovie.tmdb_id` and by `LibraryMovie.normalized_title` with `LibraryMovie.release_year` across both sources, returning 409 ProblemDetails (depends on T059, T060)
- [ ] T064 [US5] Map PostgreSQL unique violations (SQLSTATE 23505) from `ux_library_movies_tmdb_id` and `ux_library_movies_title_year` to 409 ProblemDetails in `LibraryService` (depends on T063, T061)
- [ ] T065 [US5] Set `inLibrary` on TMDB search results in `backend/src/MovieList.Api/Modules/Tmdb/TmdbEndpoints.cs` by checking `LibraryMovie.tmdb_id` values in the library (depends on T028, T059)
- [ ] T066 [P] [US5] Show the duplicate message in `frontend/src/features/search/TmdbMovieDetailsPage.tsx` and `frontend/src/features/search/ManualAddForm.tsx`, and the "In library" badge in `frontend/src/features/search/SearchResultCard.tsx` (depends on T062)

---

## Phase 8: User Story 6 - Library statistics (Priority: P2)

**Goal**: Show totals, per-status counts, and the average personal rating on the main page.

**Independent Test**: Add, rate, change, and remove movies; verify the main page statistics match (spec US6).

### Tests for User Story 6 (write first, must fail)

- [ ] T067 [P] [US6] Integration test for `GET /api/library/stats` in `backend/tests/MovieList.IntegrationTests/Library/LibraryStatisticsTests.cs`: totals per status; average uses only rated watched movies, rounded to one decimal (FR-033, FR-034); average null when none; zeros for an empty library
- [ ] T068 [P] [US6] Frontend test `frontend/tests/features/stats/StatsPanel.test.tsx`: counts displayed; "Not available" when average is null; empty-state message encouraging the first add when total is 0 (FR-035)

### Implementation for User Story 6

- [ ] T069 [US6] Implement `LibraryStatisticsQuery` in `backend/src/MovieList.Api/Modules/Library/LibraryStatisticsQuery.cs` computing totals and average from `LibraryMovie.status` and `LibraryMovie.personal_rating` (depends on T067)
- [ ] T070 [US6] Implement `GET /api/library/stats` in `backend/src/MovieList.Api/Modules/Library/LibraryEndpoints.cs` (depends on T069)
- [ ] T071 [P] [US6] Implement `getLibraryStatistics` in `frontend/src/api/libraryApi.ts` and `frontend/src/features/stats/StatsPanel.tsx`
- [ ] T072 [US6] Implement the main page `frontend/src/features/stats/MainPage.tsx` with the empty-state message, rendered on route `/` (depends on T071, T018)

---

## Phase 9: User Story 7 - Edit personal data and remove movies (Priority: P2)

**Goal**: Edit notes, edit user-entered fields, remove movies after confirmation; TMDB data is never changed.

**Independent Test**: Open a movie, edit note and rating, remove it after confirmation, and verify it is gone while TMDB is unchanged (spec US7).

### Tests for User Story 7 (write first, must fail)

- [ ] T073 [P] [US7] Contract test for note updates in `backend/tests/MovieList.IntegrationTests/Library/UpdatePersonalNoteTests.cs`: set, change, and clear `LibraryMovie.personal_note` through PATCH with null (FR-023)
- [ ] T074 [P] [US7] Contract test in `backend/tests/MovieList.IntegrationTests/Library/UpdateTmdbMovieTests.cs`: PATCH of `LibraryMovie.title`, `LibraryMovie.original_title`, `LibraryMovie.release_year`, `LibraryMovie.overview`, `LibraryMovie.genres`, or `LibraryMovie.runtime_minutes` on a tmdb movie returns 400 (FR-024)
- [ ] T075 [P] [US7] Contract test in `backend/tests/MovieList.IntegrationTests/Library/UpdateManualMovieTests.cs`: all fields of a manual movie editable (FR-024); title and year cannot be emptied; edit that matches another entry's normalized title and year returns 409 with no change saved (spec edge case)
- [ ] T076 [P] [US7] Contract test for removal in `backend/tests/MovieList.IntegrationTests/Library/RemoveLibraryMovieTests.cs`: DELETE returns 204 and removes the row; unknown id returns 404; zero TMDB calls (FR-026)
- [ ] T077 [P] [US7] Integration test in `backend/tests/MovieList.IntegrationTests/Library/ReAddAfterRemovalTests.cs`: after removal, adding the same movie succeeds with a new row and a new `LibraryMovie.date_added` (US5 scenario 3; depends on T081)
- [ ] T078 [P] [US7] Unit test in `backend/tests/MovieList.UnitTests/Library/StorageFailureTests.cs`: when the mocked repository throws, PATCH and DELETE return 500 ProblemDetails and never report success (FR-039)
- [ ] T079 [P] [US7] Frontend test `frontend/tests/features/library/LibraryMovieDetailsPage.test.tsx`: note saves and displays; TMDB fields are read-only; manual fields are editable; remove requires confirmation; cancel leaves the movie unchanged; API failure shows an error and not a success state (FR-025, FR-039)

### Implementation for User Story 7

- [ ] T080 [US7] Extend `LibraryService.UpdateAsync` in `backend/src/MovieList.Api/Modules/Library/LibraryService.cs` to update `LibraryMovie.personal_note`; for manual movies update `LibraryMovie.title`, `LibraryMovie.original_title`, `LibraryMovie.release_year`, `LibraryMovie.overview`, `LibraryMovie.genres`, `LibraryMovie.runtime_minutes` and recompute `LibraryMovie.normalized_title` with the duplicate check; reject TMDB-sourced fields with 400 (FR-024) (depends on T073, T074, T075)
- [ ] T081 [US7] Implement `LibraryService.RemoveAsync` and `DELETE /api/library/{id}` in `backend/src/MovieList.Api/Modules/Library/LibraryEndpoints.cs` returning 204 or 404 (FR-025, FR-026) (depends on T076)
- [ ] T082 [US7] Log and rethrow non-duplicate database failures from `LibraryService` so ProblemDetails 500 is returned with a structured ILogger entry (FR-039, constitution Principle V) (depends on T078)
- [ ] T083 [P] [US7] Implement `frontend/src/shared/ConfirmDialog.tsx` for removal confirmation
- [ ] T084 [US7] Implement `frontend/src/features/library/LibraryMovieDetailsPage.tsx` with note editor, manual-field edit form (TMDB fields read-only), status and rating controls, and remove action with `ConfirmDialog`; show failure messages on API errors (depends on T079, T042, T083, T080, T081)
- [ ] T085 [P] [US7] Implement `updateLibraryMovie` and `deleteLibraryMovie` in `frontend/src/api/libraryApi.ts`, and a `getLibraryMovie` call (depends on T084 test T079)

---

## Phase 10: Polish & Cross-Cutting Concerns

**Purpose**: Cross-story verification and quality

- [ ] T086 [P] Add performance test in `backend/tests/MovieList.UnitTests/Library/LibraryPerformanceTests.cs`: search, filter, and sort on 500 in-memory movies complete within 1 second (SC-005; real PostgreSQL timing is not covered)
- [ ] T087 [P] Add `frontend/tests/security/noSecrets.test.ts` checking that the frontend source and build output contain no TMDB token or Authorization header (FR-041)
- [ ] T088 [P] Verify `backend/src/MovieList.Api/Modules/Tmdb/TmdbClient.cs` does not filter adult results (FR-042) and add a unit test in `backend/tests/MovieList.UnitTests/Tmdb/TmdbClientRequestTests.cs` asserting the request has no adult filter
- [ ] T089 [P] Review all user-visible strings in `frontend/src` and `backend/src/MovieList.Api` for English-only text (FR-043)
- [ ] T090 Run the automated validation from `specs/001-movie-library-mvp/quickstart.md` (backend and frontend; no Docker required) and fix any failures without skipping tests
- [ ] T091 Run manual scenarios 1 to 5 from `specs/001-movie-library-mvp/quickstart.md` and confirm the attribution notice on pages showing TMDB data

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: no dependencies
- **Foundational (Phase 2)**: depends on Setup; blocks all user stories
- **User Stories (Phases 3 to 9)**: depend on Foundational. US1 and US2 are P1; US3 to US7 are P2. US2 extends the PATCH endpoint and US5 extends the add paths, so start them after US1 and US4 respectively.
- **Polish (Phase 10)**: depends on all desired stories

### User Story Dependencies

- **US1 (P1)**: after Foundational; no story dependencies
- **US2 (P1)**: after US1 (needs library entries to rate)
- **US3 (P2)**: after US1 (needs library data); independent of US2 for listing
- **US4 (P2)**: after Foundational; reuses `LibraryService` from US1
- **US5 (P2)**: after US1 and US4 (adds checks to both add paths)
- **US6 (P2)**: after US1, US2 (needs rated movies)
- **US7 (P2)**: after US2 and US4 (edits rely on status and manual entries); T077 depends on T081

### Within Each User Story

- Tests MUST be written and FAIL before implementation
- Rules and models before services; services before endpoints; backend before frontend integration

### Parallel Opportunities

- Setup tasks T003 to T006 run in parallel
- Foundational frontend tasks T015 and T017 run in parallel
- All test tasks in a story marked [P] run in parallel
- Frontend and backend tasks in the same story run in parallel once contracts from `contracts/library-api.yaml` are agreed

---

## Parallel Example: User Story 1

```text
# Write all US1 tests together (must fail first):
T019 TMDB search contract test
T020 TMDB details contract test
T021 TMDB mapper unit tests
T022 TMDB add contract test
T023 SearchForm frontend test
T024 SearchResultCard frontend test

# Then implementation with parallel frontend and backend:
T025 TmdbOptions
T031 frontend API modules
T032 posterUrl helper
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (blocks all stories)
3. Complete Phase 3: User Story 1
4. **STOP and VALIDATE**: run US1 tests and scenario 1 from quickstart.md
5. Demo if ready

### Incremental Delivery

1. Setup + Foundational
2. US1 (MVP) -> validate
3. US2 -> validate (P1 complete)
4. US3, US4, US5, US6, US7 in order -> validate each
5. Polish

---

## Notes

- **Resolved**: FR-031 now excludes personal rating sort with no rated movies, where ties are ordered by title A-Z (spec edge case, confirmed by the product owner). T047 is unblocked.
- **Test approach (decided)**: product owner chose unit tests only, no Docker or database. Constitution amended to 2.0.0 (Principle IV). The IntegrationTests project is removed. Test tasks use mocks or EF Core InMemory data.
- Stories share `LibraryService` and `LibraryEndpoints.cs`; tasks touching these files within one story must run sequentially.
- Commits are created only after user review (per `.github/copilot-instructions.md`).

## Format Validation

All tasks use the form `- [ ] Txxx [P?] [USn?] Description with file path`. Setup, Foundational, and Polish tasks have no story label. Total: 91 tasks; T047 is unblocked and kept.
