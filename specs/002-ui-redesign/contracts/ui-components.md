# UI Component Contracts: MovieList UI Redesign

Documents the props of the shared components (constitution principle II). Types are descriptive; the exact TypeScript lives in the code.

## AppShell

- Renders: sidebar (logo, Home, Search, Library) at wide widths; compact icon sidebar at medium widths; bottom bar at narrow widths; page `Outlet`; TMDB attribution.
- No props. Active item derives from the current route prefix: `/` Home; `/search` and `/tmdb/*` Search; `/library` and `/library/*` Library.
- Must not render a Settings item or duplicate items.

## MovieCard

| Prop | Type | Notes |
|------|------|-------|
| `href` | string | Details route; the card is a link |
| `title` | string | Required |
| `releaseYear` | number or null | Omitted when null |
| `posterPath` | string or null | Placeholder when null or on load error |
| `status` | `want_to_watch`, `watched`, or undefined | Badge shown when set |
| `tmdbRating` | number or null | Badge omitted when null |
| `personalRating` | number or null | Shown as `n/10`, separate from TMDB rating |
| `footer` | node, optional | Used by Search for the add action |

Poster area uses a 2:3 ratio. No action buttons inside the link area.

## PosterGrid

- Wraps cards in a responsive CSS grid: 2 columns below 640 px, more columns as width grows, no horizontal overflow.

## CollectionBrowser

| Prop | Type | Notes |
|------|------|-------|
| `defaultSort` | string | `added_desc` on Home and Library |
| `emptyAction` | node, optional | Link to Search for an empty library |

- Controls: search input, status chips (All Movies, Want to Watch, Watched), sort select.
- States: loading, error, empty library, no matches, populated grid.
- Reads only the local library API; never calls TMDB.

## SearchResultCard

- Wraps `MovieCard` with `footer`: "Add to Library" button, or an "In Library" label when `inLibrary` is true or after a successful or duplicate add.
- A failed add shows an error message and keeps the button.

## HomeHero

- Heading "My Movie Collection", welcome text, "Discover Movies" link to `/search`, blurred poster collage background (up to 8 posters) or a gradient fallback.

## StatsPanel

- Tiles: Total Movies, Want to Watch, Watched, Average Rating ("Not available" when null).
