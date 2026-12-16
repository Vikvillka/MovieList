# Implementation Plan: Search Page Collections

**Branch**: `003-search-collections` | **Date**: 2026-12-16 | **Spec**: [spec.md](spec.md)

## Summary

Add a backend endpoint `GET /api/tmdb/collections/{key}` that returns up to 20 movies of a fixed collection (with the in-library flag), and a frontend section on the Search page with independent horizontally scrollable rows. No database changes and no new dependencies.

## Technical Context

**Language/Version**: .NET (existing API project), TypeScript 7 and React 19 (existing frontend)

**Primary Dependencies**: None added

**Storage**: N/A (no schema change)

**Testing**: xUnit with the existing `FakeTmdbClient` and recording `HttpMessageHandler`; Vitest and Testing Library

**Constraints**: TMDB token stays server-side; no adult filter parameter; each row independent; unit tests only (Constitution IV)

## Constitution Check

| Principle | Status | Notes |
|-----------|--------|-------|
| I. Modular Features | Pass | `TmdbCollections` and row components are small single-purpose modules |
| II. Explicit Interfaces | Pass | [contracts/collections-api.md](contracts/collections-api.md) |
| III. Test-First | Pass | Tests precede implementation per task order |
| IV. Unit Testing Only | Pass | Fakes and mocks only |
| V. Simplicity | Pass | Fixed list, one endpoint per row, no caching layer |
| Tech and scope | Pass | No new dependencies; TMDB stays the only provider; secrets stay server-side |

## Research Decisions

- **One endpoint per collection** (not one for all rows): rows load and fail independently; a slow or failing TMDB call affects one row.
- **TMDB sources**: Top Rated uses `movie/top_rated`; New Releases uses `movie/now_playing`; genre rows use `discover/movie` with the genre id, `sort_by=popularity.desc`, and `vote_count.gte=100`. No adult parameter is sent.
- **Genre ids**: Thriller 53, Horror 27, Drama 18, Comedy 35, Sci-Fi 878, Action 28, Animation 16.
- **Titles live in the frontend** (display order and labels); the backend owns keys and TMDB mapping. Unknown keys return 404.
- **Scrolling**: native CSS `overflow-x: auto` with scroll snap; arrow buttons call `scrollBy` and are hidden by CSS on narrow or touch screens.
- **Clearing search**: `SearchForm` reports an emptied field; `SearchPage` then drops results and shows the rows again.

## Project Structure

```text
specs/003-search-collections/
├── spec.md
├── plan.md
├── tasks.md
└── contracts/collections-api.md

backend/src/MovieList.Api/Modules/Tmdb/
├── TmdbCollections.cs          # key, TMDB path
├── ITmdbClient.cs              # + GetCollectionAsync
├── TmdbClient.cs               # + implementation
├── TmdbDtos.cs                 # + TmdbCollectionDto
└── TmdbEndpoints.cs            # + GET /collections/{key}

backend/tests/MovieList.UnitTests/
├── Infrastructure/FakeTmdbClient.cs
└── Tmdb/TmdbCollectionEndpointTests.cs, TmdbClientRequestTests.cs

frontend/src/
├── api/tmdbApi.ts              # + getCollection
└── features/search/
    ├── collections.ts          # keys and titles
    ├── CollectionRow.tsx       # one scrollable row
    ├── CollectionRows.tsx      # the list of rows
    ├── Collections.css
    ├── SearchForm.tsx          # + onClear
    └── SearchPage.tsx          # shows rows when no search
frontend/tests/features/search/CollectionRow.test.tsx, SearchPage.test.tsx
```
