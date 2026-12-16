# Contract: Collections API

## GET /api/tmdb/collections/{key}

Returns up to 20 movies of one fixed collection.

**Keys**: `top_rated`, `new_releases`, `thriller`, `horror`, `drama`, `comedy`, `sci_fi`, `action`, `animation`.

**200** `{ "key": string, "results": TmdbSearchResult[] }` where `TmdbSearchResult` is the shape returned by `GET /api/tmdb/search` (including `inLibrary`).

**404** ProblemDetails for an unknown key (no TMDB call is made).

**503** ProblemDetails when TMDB is unavailable.

No adult-content parameter is sent to TMDB.
