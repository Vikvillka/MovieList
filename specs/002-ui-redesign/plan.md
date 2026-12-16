# Implementation Plan: MovieList UI Redesign

**Branch**: `002-ui-redesign` | **Date**: 2026-12-16 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/002-ui-redesign/spec.md`

## Summary

Restyle the existing frontend into a dark cinematic UI: a shared app shell (desktop sidebar, mobile bottom bar), a Home page with hero, statistics, and collection grid, a poster-grid Search page with inline "Add to Library", and a poster-grid Library page. One shared `MovieCard` is used on all pages. The change is frontend-only: no backend, API, or database changes. Styling uses plain CSS with design tokens; no new dependencies.

## Technical Context

**Language/Version**: TypeScript 7 (`~7.0.2`), React 19, react-router-dom 7 (existing)

**Primary Dependencies**: None added. Plain CSS (global tokens in `index.css`, per-component CSS files imported by components); icons as inline SVG

**Storage**: N/A (no data changes)

**Testing**: Vitest, `@testing-library/react`, `@testing-library/user-event` (existing). Layout and responsive behavior are checked manually per quickstart.md (jsdom does not evaluate CSS media queries)

**Target Platform**: Modern evergreen browsers; desktop, tablet, mobile viewports

**Project Type**: Web application (frontend-only change)

**Performance Goals**: A library of 500 movies renders in one grid without noticeable lag; posters use `loading="lazy"`

**Constraints**: No horizontal page overflow at 360 px, 768 px, 1280 px; existing API contracts unchanged; only real TMDB posters; English-only text; TMDB attribution visible

**Scale/Scope**: 3 pages restyled, 2 details pages re-themed, 1 new shell, 1 shared card, 1 shared collection browser

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-checked after Phase 1 design.*

| Principle | Status | Notes |
|-----------|--------|-------|
| I. Modular Features | Pass | Shell, card, and collection browser are small modules with one purpose each |
| II. Explicit Interfaces | Pass | Component props documented in [contracts/ui-components.md](contracts/ui-components.md) |
| III. Test-First | Pass | Tests for each story are written before implementation in tasks |
| IV. Unit Testing Only | Pass | Component unit tests only; responsive and visual checks are manual |
| V. Simplicity and Observability | Pass | No new dependencies, no UI framework, no state library |
| Tech constraints | Pass | React and TypeScript; no secrets in the frontend |
| Scope | Pass | No new product features; Watching, Settings, theme toggle, pagination excluded |

No violations; Complexity Tracking is empty.

## Project Structure

### Documentation (this feature)

```text
specs/002-ui-redesign/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── ui-components.md
├── checklists/
│   └── requirements.md
└── tasks.md             # created by /speckit-tasks
```

### Source Code (repository root)

```text
frontend/
├── src/
│   ├── index.css                         # design tokens, resets, base typography (replaces template styles)
│   ├── App.tsx                           # routes inside the shell layout
│   ├── App.css                           # removed (Vite template leftovers)
│   ├── shared/
│   │   ├── layout/
│   │   │   ├── AppShell.tsx              # sidebar + bottom bar + outlet + attribution
│   │   │   ├── AppShell.css
│   │   │   └── navItems.ts               # Home, Search, Library definitions
│   │   ├── cards/
│   │   │   ├── MovieCard.tsx             # shared poster card
│   │   │   ├── MovieCard.css
│   │   │   ├── PosterGrid.tsx            # responsive grid wrapper
│   │   │   └── StatusBadge.tsx
│   │   ├── icons.tsx                     # inline SVG icons
│   │   ├── posterUrl.ts                  # existing
│   │   └── TmdbAttribution.tsx           # existing, restyled
│   └── features/
│       ├── stats/
│       │   ├── MainPage.tsx              # hero + stats + collection browser
│       │   ├── HomeHero.tsx              # poster collage hero
│       │   └── StatsPanel.tsx            # restyled stat tiles
│       ├── library/
│       │   ├── LibraryPage.tsx           # heading, count, Add Movie, collection browser
│       │   ├── CollectionBrowser.tsx     # search, status chips, sort, grid, states
│       │   ├── useLibraryList.ts         # shared list loading hook
│       │   └── LibraryFilters.tsx        # restyled (chips + select)
│       └── search/
│           ├── SearchPage.tsx            # grid, states, Load more
│           ├── SearchResultCard.tsx      # MovieCard + Add to Library / In Library
│           └── SearchForm.tsx            # prominent input
└── tests/
    ├── shared/                           # AppShell, MovieCard, PosterGrid tests
    └── features/                         # updated page tests
```

Details pages (`TmdbMovieDetailsPage`, `LibraryMovieDetailsPage`) are re-themed only; their behavior is unchanged.

**Structure Decision**: Keep the existing feature-folder layout. Add `shared/layout` and `shared/cards` for cross-page pieces. Existing page tests are updated in place for the new markup.

## Complexity Tracking

No violations.
