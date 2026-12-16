# Quickstart: MovieList UI Redesign

Validation guide for the redesign. See [spec.md](spec.md) and [contracts/ui-components.md](contracts/ui-components.md).

## Prerequisites

Same as `specs/001-movie-library-mvp/quickstart.md`: .NET SDK, Node.js, PostgreSQL with migrations applied, TMDB read access token and connection string in user secrets.

## Run

1. Backend: `cd backend/src/MovieList.Api; dotnet run --launch-profile http`.
2. Frontend: `cd frontend; npm install; npm run dev`, then open `http://localhost:5173`.

## Automated validation

1. `npm test` in `frontend` (Vitest).
2. `npm run lint` and `npm run build` in `frontend`.
3. `dotnet test backend/MovieList.sln` (unchanged; must still pass).
4. Expected: everything passes; no test skipped.

## Manual validation

Use a library with at least 12 movies, some with and some without poster, year, and rating.

### Scenario 1: Shell and navigation
1. Open `/`, `/search`, `/library`. Expected: same dark layout, sidebar with logo, Home, Search, Library, no Settings; active item highlighted.
2. Open a movie details page from Library and from Search. Expected: the originating section stays highlighted.
3. Reload each page. Expected: the same route is shown.

### Scenario 2: Home
1. Expected: hero "My Movie Collection", welcome text, "Discover Movies" leading to `/search`, blurred poster collage background.
2. Expected: tiles Total Movies, Want to Watch, Watched, Average Rating; no Watching tile.
3. Use the collection search, filter, and sort. Expected: grid updates; default order is newest added.
4. With an empty library. Expected: gradient hero and an empty-state message.

### Scenario 3: Search
1. Search for a title. Expected: poster grid with title, year, TMDB rating, short overview, "Add to Library".
2. Add a result. Expected: success feedback and "In Library".
3. Search again for the same title. Expected: that card shows "In Library".
4. Search with only spaces, with a nonsense query, and with an invalid token. Expected: message, empty state, error state with manual add.
5. Use "Load more". Expected: next page appended.

### Scenario 4: Library
1. Expected: "My Library", total count, "Add Movie" leading to `/search`.
2. Use search, All Movies, Want to Watch, Watched, and each sort. Expected: grid updates; no TMDB error with an invalid token.
3. Expected: each card shows status; TMDB and personal rating shown separately; click opens details.
4. Filter to no matches and view an empty library. Expected: matching empty states.

### Scenario 5: Responsive
1. In browser dev tools set widths 1280, 768, and 360 px for all three pages.
2. Expected: sidebar, then compact navigation, then bottom bar; two-column grid on mobile; no horizontal scrolling.

### Scenario 6: Cards
1. Expected: posters keep a 2:3 ratio; missing or broken posters show the same placeholder; missing year or rating is omitted.
2. Expected: TMDB attribution is visible on pages showing TMDB data.

## Done when

- All automated checks pass.
- All manual scenarios match the expected results.
