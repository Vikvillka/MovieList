# Tasks: MovieList UI Redesign

**Input**: Design documents from `/specs/002-ui-redesign/`

**Prerequisites**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md), [data-model.md](data-model.md), [contracts/ui-components.md](contracts/ui-components.md), [quickstart.md](quickstart.md)

**Tests**: REQUIRED (Constitution III, Test-First; IV, unit tests only). Within each story, test tasks MUST be written first and MUST fail before implementation. Responsive and visual behavior is verified manually (T033).

**Scope**: Frontend only. No backend, API, or database changes. No new dependencies.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: US1 to US6 as defined in spec.md; used only in user story phases
- Frontend sources in `frontend/src/`, tests in `frontend/tests/`

---

## Phase 1: Setup

- [X] T001 Replace the Vite template styles in `frontend/src/index.css` with design tokens (dark background, violet accent, radii, spacing, typography) and base resets; delete `frontend/src/App.css` and its import (FR-001)

---

## Phase 2: Foundational - Shared movie card (User Story 5, Priority: P2, but blocks US2, US3, US4)

**Goal**: One card design used on Home, Search, and Library with a 2:3 poster and consistent placeholders.

**Independent Test**: Render `MovieCard` with full and with missing data and verify output (spec US5).

### Tests (write first, must fail)

- [X] T002 [P] [US5] Test `frontend/tests/shared/cards/MovieCard.test.tsx`: poster, title, year; placeholder when `posterPath` is null and after an image load error; year, TMDB rating, and personal rating omitted when null; personal rating shown as `n/10` separately from the TMDB rating; status badge shown only when `status` is set; card is a link to `href`; `footer` slot rendered outside the link (FR-019, FR-020, FR-021)
- [X] T003 [P] [US5] Test `frontend/tests/shared/cards/PosterGrid.test.tsx` and `StatusBadge.test.tsx`: grid renders children in a list; badge shows "Want to Watch" and "Watched" and never "Watching" (FR-026)

### Implementation

- [X] T004 [P] [US5] Create inline SVG icons (home, search, library, star, film) in `frontend/src/shared/icons.tsx`
- [X] T005 [US5] Implement `StatusBadge.tsx`, `PosterGrid.tsx`, `MovieCard.tsx`, and `MovieCard.css` in `frontend/src/shared/cards/` per [contracts/ui-components.md](contracts/ui-components.md): `aspect-ratio: 2 / 3`, lazy-loaded posters, responsive grid with two columns on mobile (depends on T002, T003, T004)

**Checkpoint**: Shared card ready.

---

## Phase 3: User Story 1 - Consistent shell and navigation (Priority: P1)

**Goal**: Sidebar on desktop, compact navigation on tablet, bottom bar on mobile, active item highlighted, TMDB attribution on every page.

**Independent Test**: Open each route and verify the shell, active item, and navigation.

### Tests (write first, must fail)

- [X] T006 [P] [US1] Test `frontend/tests/shared/layout/AppShell.test.tsx`: logo, Home, Search, Library links present; no Settings link and no duplicate items; active item for `/`, `/search`, `/tmdb/1` (Search), `/library`, `/library/abc` (Library); attribution rendered (FR-002, FR-003, FR-025)
- [X] T007 [US1] Update `frontend/tests/App.test.tsx` for the shell layout and add a not-found route test with a link to Home (spec Edge Cases)

### Implementation

- [X] T008 [US1] Implement `navItems.ts`, `AppShell.tsx`, and `AppShell.css` in `frontend/src/shared/layout/`: sidebar at wide widths, icon-only sidebar at medium widths, bottom bar at narrow widths, `NavLink` active state, outlet, restyled attribution (depends on T004, T006)
- [X] T009 [US1] Update `frontend/src/App.tsx` to render routes inside the `AppShell` layout route and add the not-found route; restyle `frontend/src/shared/TmdbAttribution.tsx` (depends on T007, T008)

**Checkpoint**: All pages share the shell.

---

## Phase 4: User Story 2 - Discover movies and add them (Priority: P1)

**Goal**: Search results as a poster grid with inline "Add to Library" and "In Library" state.

**Independent Test**: Search a title, add a result from its card, confirm the card shows "In Library".

### Tests (write first, must fail)

- [X] T010 [P] [US2] Update `frontend/tests/features/search/SearchResultCard.test.tsx`: renders through `MovieCard`; short overview shown only when non-blank; "Add to Library" button not inside the link; click calls `addTmdbMovie` and shows "In Library" with success feedback; 409 shows "In Library" with the duplicate message; other failure shows an error and keeps the button; `inLibrary` result shows no button (FR-011, FR-012)
- [X] T011 [P] [US2] Add `frontend/tests/features/search/SearchPage.test.tsx`: loading state; empty-results state; error state offers manual add; grid renders results; "Load more" appends the next page; no sort control (FR-013, FR-014)
- [X] T012 [P] [US2] Update `frontend/tests/features/search/SearchForm.test.tsx` and `DuplicateMessage.test.tsx` for the new markup while keeping their assertions (whitespace rejected, no API call, duplicate message)

### Implementation

- [X] T013 [US2] Rework `frontend/src/features/search/SearchResultCard.tsx` to wrap `MovieCard` with the add action and in-library state (depends on T005, T010)
- [X] T014 [US2] Restyle `frontend/src/features/search/SearchForm.tsx` as a prominent search input (depends on T012)
- [X] T015 [US2] Rework `frontend/src/features/search/SearchPage.tsx` to use `PosterGrid`, loading, empty, and error states, "Load more", and the manual-add entry (depends on T011, T013, T014)

**Checkpoint**: Search works as a discovery grid.

---

## Phase 5: User Story 3 - Manage the library (Priority: P1)

**Goal**: "My Library" with count, local search, status chips, sort, and a poster grid; one `CollectionBrowser` shared with Home.

**Independent Test**: With movies of both statuses, search, filter, sort, and open a card.

### Tests (write first, must fail)

- [X] T016 [P] [US3] Test `frontend/tests/features/library/useLibraryList.test.tsx`: loads with given status, search, and sort; ignores stale responses; exposes loading, error, and movies
- [X] T017 [P] [US3] Update `frontend/tests/features/library/LibraryPage.test.tsx`: heading "My Library", total count, "Add Movie" link to `/search`; chips All Movies, Want to Watch, Watched with the selected chip highlighted and no Watching chip; search and sort pass parameters to the API; cards link to `/library/:id` and show status and separate ratings; empty-library and no-matches states; no TMDB module imported (FR-015 to FR-018)

### Implementation

- [X] T018 [US3] Implement `frontend/src/features/library/useLibraryList.ts` moving the load and stale-response logic out of `LibraryPage` (depends on T016)
- [X] T019 [US3] Restyle `frontend/src/features/library/LibraryFilters.tsx` as a search input, status chips, and a sort select (depends on T017)
- [X] T020 [US3] Implement `frontend/src/features/library/CollectionBrowser.tsx`: filters, `PosterGrid` of `MovieCard`, loading, error, empty, and no-matches states, `defaultSort` and `emptyAction` props (depends on T005, T018, T019)
- [X] T021 [US3] Rework `frontend/src/features/library/LibraryPage.tsx` with heading, subtitle, total count, "Add Movie" link, and `CollectionBrowser` (depends on T020)

**Checkpoint**: Library page complete; `CollectionBrowser` ready for Home.

---

## Phase 6: User Story 4 - Home overview (Priority: P2)

**Goal**: Hero, statistics, and the collection grid on Home.

**Independent Test**: With a populated library open Home and verify the hero, tiles, and grid; with an empty library verify the fallback.

### Tests (write first, must fail)

- [X] T022 [P] [US4] Test `frontend/tests/features/stats/HomeHero.test.tsx`: heading "My Movie Collection", welcome text, "Discover Movies" link to `/search`; collage shows at most 8 library posters; gradient fallback when no posters (FR-006, FR-007)
- [X] T023 [P] [US4] Update `frontend/tests/features/stats/StatsPanel.test.tsx`: tiles Total Movies, Want to Watch, Watched, Average Rating; "Not available" when null; no Watching tile; empty-library message (FR-008, FR-010)
- [X] T024 [P] [US4] Add `frontend/tests/features/stats/MainPage.test.tsx`: hero, tiles, and collection browser render; default sort is newest added; link to the Library page (FR-009)

### Implementation

- [X] T025 [US4] Implement `frontend/src/features/stats/HomeHero.tsx` with the blurred poster collage and gradient fallback, using the unfiltered `listLibraryMovies` call (depends on T022)
- [X] T026 [US4] Restyle `frontend/src/features/stats/StatsPanel.tsx` as stat tiles with icons (depends on T004, T023)
- [X] T027 [US4] Rework `frontend/src/features/stats/MainPage.tsx` to compose `HomeHero`, `StatsPanel`, and `CollectionBrowser` with the Library link (depends on T020, T024, T025, T026)

**Checkpoint**: Home complete.

---

## Phase 7: User Story 6 - Responsive layout and polish (Priority: P2)

**Purpose**: Details pages, English-only text, and cross-cutting verification.

- [X] T028 [P] [US6] Re-theme `frontend/src/features/library/LibraryMovieDetailsPage.tsx` and `frontend/src/features/search/TmdbMovieDetailsPage.tsx` (and their child controls) with the shared tokens without changing behavior; adjust their existing tests only where markup changed (FR-027)
- [X] T029 [P] [US6] Add breakpoint styles for the shell and grids (about 1024 px and 640 px) in `AppShell.css`, `MovieCard.css`, and page CSS; ensure no horizontal overflow at 360 px (FR-024)
- [X] T030 [P] Update `frontend/tests/security/noSecrets.test.ts` only if its scanned paths changed; confirm no TMDB token or Authorization header appears in sources or build output
- [X] T031 [P] Review all user-visible strings in `frontend/src` for English-only text and for the absence of the word "Watching" (FR-025, FR-026)
- [X] T032 Run `npm run lint`, `npm run build`, `npm test` in `frontend` and `dotnet test backend/MovieList.sln`; fix failures without skipping tests
- [ ] T033 Run the manual scenarios from [quickstart.md](quickstart.md) (shell, Home, Search, Library, responsive widths 1280, 768, 360, cards) and confirm the TMDB attribution notice

---

## Phase 8: User Story 7 - Concise movie details with quick rating (Priority: P2)

**Goal**: Compact library details page with segmented status buttons and a one-click 1 to 10 rating.

**Independent Test**: Switch a movie to Watched, rate it, change and clear the rating, switch back to Want to Watch.

### Tests (write first, must fail)

- [X] T034 [P] [US7] Rewrite `frontend/tests/features/library/StatusControl.test.tsx`: two buttons Want to Watch and Watched; the current one has `aria-pressed`; clicking the other reports it; clicking the current one reports nothing (FR-029)
- [X] T035 [P] [US7] Rewrite `frontend/tests/features/library/RatingControl.test.tsx`: Want to Watch hides the buttons and shows "Ratings require the Watched status."; Watched shows buttons 1 to 10 with the current one pressed; clicking a number saves it; clicking the pressed number saves null; no text input (FR-030)
- [X] T036 [P] [US7] Update `frontend/tests/features/library/LibraryMovieDetailsPage.test.tsx`: title is the page heading once loaded, with year, runtime, genres, and TMDB rating shown; status and rating changes call `updateLibraryMovie` immediately; a failed save shows an error and keeps the previous values; removal stays behind the confirmation dialog (FR-028, FR-031)

### Implementation

- [X] T037 [US7] Rework `frontend/src/features/library/StatusControl.tsx` into segmented buttons (depends on T034)
- [X] T038 [US7] Rework `frontend/src/features/library/RatingControl.tsx` into ten rating buttons with clear-on-reselect (depends on T035)
- [X] T039 [US7] Rework the layout of `frontend/src/features/library/LibraryMovieDetailsPage.tsx` and `frontend/src/shared/Details.css`: poster left; title, meta line, TMDB rating, status, rating, note right; overview below; small secondary remove action (depends on T036 to T038)
- [ ] T040 [US7] Re-run `npm test`, `npm run lint`, `npx tsc -b --noEmit`, and the details scenarios of [quickstart.md](quickstart.md) at 1280, 768, and 360 px

---

## Dependencies & Execution Order

- **Phase 1** (T001) first.
- **Phase 2** (cards) blocks US2, US3, and US4.
- **US1** (shell) depends on T001 and T004; it can run in parallel with Phase 2 test writing.
- **US2** and **US3** depend on Phase 2 and are independent of each other; both can start after T005.
- **US4** depends on US3 (`CollectionBrowser`, T020).
- **Phase 7** depends on all stories; T029 runs once the page markup is final.
- Within each story: tests first and failing, then components, then pages.

### Parallel Opportunities

- T002, T003, T004 together.
- T006 with T010 to T012 and T016 to T017 (different files).
- T022 to T024 together.
- T028 to T031 together.

## Implementation Strategy

1. Setup, then shared card.
2. Shell (US1) to give every page the new frame.
3. Search (US2) and Library (US3), then Home (US4).
4. Polish, responsive pass, and manual validation.
5. After each logical stage: run relevant tests, review `git diff`, and create a local commit (no push without permission).

## Notes

- The shared card is labeled US5 because it fulfills that story, but it is built first because other stories depend on it.
- No task touches the backend, database, API contracts, or dependencies.
- The Watching status, Settings, theme toggle, library pagination, and search sorting are intentionally absent (spec Scope).

## Format Validation

All tasks use the form `- [ ] Txxx [P?] [USn?] Description with file path`. Total: 40 tasks.
