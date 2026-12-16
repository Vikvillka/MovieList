# Data Model: MovieList UI Redesign

No data model changes. The redesign reads the existing `LibraryMovie` and `LibraryStatistics` shapes from `specs/001-movie-library-mvp/data-model.md` and the existing API in `specs/001-movie-library-mvp/contracts/library-api.yaml`.

## Fields used by the UI

| UI element | Source field |
|------------|--------------|
| Card poster | `posterPath` (TMDB image base from `posterUrl.ts`) |
| Card title, year | `title`, `releaseYear` |
| Status badge | `status` (`want_to_watch`, `watched`) |
| TMDB rating badge | `tmdbRating` |
| Personal rating | `personalRating` (shown as `n/10`) |
| Recently Added order | `dateAdded` via sort `added_desc` |
| Search card in-library state | `inLibrary` on TMDB search results |
| Hero collage | `posterPath` of the unfiltered library list |
| Statistics tiles | `total`, `wantToWatch`, `watched`, `averagePersonalRating` |

No Watching status exists; no new fields, tables, or migrations are introduced.
