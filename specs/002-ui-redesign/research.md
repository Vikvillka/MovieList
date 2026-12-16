# Research: MovieList UI Redesign

## 1. Styling approach

- **Decision**: Plain CSS with CSS custom properties (design tokens) in `index.css`, plus one CSS file per shared component.
- **Rationale**: No new dependency is needed (constitution V); Vite handles CSS imports natively; tokens give a consistent dark theme and violet accent.
- **Alternatives considered**: Tailwind CSS (new dependency and build config for a small app), CSS-in-JS (runtime cost and dependency), a component library (heavy and constrains the cinematic look).

## 2. Layout and navigation

- **Decision**: A layout route in `App.tsx` renders `AppShell` with an `Outlet`. At width >= 1024 px a fixed sidebar is shown; at 640 to 1023 px a compact icon-only sidebar; below 640 px a bottom bar. Active item uses `NavLink`. Details routes keep the originating section highlighted by matching path prefixes (`/tmdb/*` highlights Search, `/library/*` highlights Library).
- **Rationale**: One component, CSS breakpoints only, no JS resize logic.
- **Alternatives considered**: Separate mobile and desktop components switched in JS (duplicate markup, hydration of window size).

## 3. Shared movie card

- **Decision**: One `MovieCard` with a 2:3 poster (`aspect-ratio: 2 / 3`), title, year, optional status badge, optional TMDB rating badge, optional personal rating, and a footer slot used by the Search card for "Add to Library" / "In Library". The whole card is a link to the details page.
- **Rationale**: Satisfies FR-019 to FR-021 with a single component; the slot avoids a second card design.
- **Alternatives considered**: Separate Search and Library cards (violates the consistency goal).

## 4. Home hero collage

- **Decision**: `HomeHero` loads the unfiltered library once (existing `GET /api/library?status=all&sort=added_desc`) and renders up to 8 poster images as a blurred CSS background grid. With no posters it renders a gradient.
- **Rationale**: No backend change; reuses an existing endpoint. Only real TMDB posters are used (FR-022).
- **Alternatives considered**: Backdrop images (needs a new stored field and migration, out of scope); a static stock image (forbidden).

## 5. Collection browser shared by Home and Library

- **Decision**: Extract `CollectionBrowser` and `useLibraryList` from the current `LibraryPage`; Home and Library render the same component with different headings and default sort. The existing request-ordering guard (ignore stale responses) moves into the hook.
- **Rationale**: Home and Library both need search, filters, sort, grid, and states (spec FR-009, FR-016); sharing prevents duplicated logic.
- **Alternatives considered**: Copying the page logic (drift risk).

## 6. Add to Library from Search cards

- **Decision**: `SearchResultCard` calls `addTmdbMovie(tmdbId)`. On success it flips to "In Library" with a success message; on 409 it also shows "In Library" with the duplicate message; on other errors it shows an error and stays addable. The button is not nested inside the card link (separate focusable element).
- **Rationale**: Meets spec US2 scenarios 3, 4, 9 using the existing API and error mapping (`addErrorMessage`).
- **Alternatives considered**: Adding only from the details page (the reference shows direct add on cards).

## 7. Search sorting

- **Decision**: No sort control on Search (spec FR-014).
- **Rationale**: TMDB search results come in relevance order; the API contract offers no sort parameter.

## 8. Statistics tiles

- **Decision**: Four tiles (Total Movies, Want to Watch, Watched, Average Rating) from the existing stats endpoint; no Watching tile.
- **Rationale**: Matches spec FR-008 and the two-status rule.

## 9. Testing approach

- **Decision**: Component tests for shell navigation and active state, `MovieCard` variants, Search card add flow, collection browser states, hero fallback, and stats tiles. Responsive and visual behavior is verified manually.
- **Rationale**: Constitution IV allows unit tests only; jsdom does not apply media queries.
- **Alternatives considered**: Browser end-to-end tests (excluded by Constitution IV).

## 10. Images and performance

- **Decision**: Use `loading="lazy"` and `decoding="async"` on posters; keep the existing TMDB image base and size in `posterUrl.ts`.
- **Rationale**: Up to 500 cards on Home or Library without pagination.
