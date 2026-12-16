# Feature Specification: Search Page Collections

**Feature Branch**: `003-search-collections`

**Created**: 2026-12-16

**Status**: Draft

**Input**: User description: "On the Search page, when there is no search, show horizontally scrollable rows (collections) of movies by category: highest rated, newest, thrillers, horror, drama, and so on."

## Clarifications

### Session 2026-12-16

- Q: Which categories are shown? → A: Top Rated, New Releases, Thriller, Horror, Drama, Comedy, Sci-Fi, Action, Animation, in this order.
- Q: How many movies per row? → A: 20 (one TMDB page); no further paging inside a row.
- Q: How are rows scrolled? → A: Horizontal scrolling (touch swipe, wheel, trackpad) plus left and right arrow buttons on wide screens.
- Q: When do the rows appear? → A: Before the first search, and again whenever the search field is cleared after a search.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Browse collections to discover movies (Priority: P1)

A user opens Search without typing anything and sees titled rows of movies. They scroll a row sideways, open a movie, or add it to the library straight from its card.

**Why this priority**: Gives the Search page content without requiring a query and speeds up discovery.

**Independent Test**: Open `/search` with no query and verify the rows, scrolling, and adding a movie from a row.

**Acceptance Scenarios**:

1. **Given** Search with no query, **When** the page loads, **Then** rows titled Top Rated, New Releases, Thriller, Horror, Drama, Comedy, Sci-Fi, Action, and Animation are shown in that order, each with up to 20 movie cards.
2. **Given** a row, **When** the user scrolls it sideways or uses the arrow buttons, **Then** more cards come into view without the page scrolling horizontally.
3. **Given** a row card, **When** the user clicks the card, **Then** the TMDB movie details view opens.
4. **Given** a row card for a movie not in the library, **When** the user selects "Add to Library", **Then** the movie is added and the card shows "In Library".
5. **Given** a row card for a movie already in the library, **When** the row is shown, **Then** the card shows "In Library" and no add action.
6. **Given** a row is loading, **When** the page is shown, **Then** that row shows a loading state while the other rows remain usable.
7. **Given** a row fails to load, **When** the error occurs, **Then** only that row shows an error with a "Try again" action.
8. **Given** the user submits a search, **When** results arrive, **Then** the rows are hidden and the search results are shown.
9. **Given** the user cleared the search field after searching, **When** the field becomes empty, **Then** the search results are hidden and the rows are shown again.

### Edge Cases

- A row returns fewer than 20 movies: the available cards are shown.
- A row returns no movies: the row shows a short empty message.
- Posters, years, ratings, or overviews are missing: cards follow the shared card rules.
- TMDB is unavailable: every row shows its own error; the search form and the library stay usable.
- Touch devices: arrow buttons are hidden and swiping scrolls the row.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The Search page MUST show collection rows when no search has been submitted or the search field is empty.
- **FR-002**: The rows MUST be, in order: Top Rated, New Releases, Thriller, Horror, Drama, Comedy, Sci-Fi, Action, Animation.
- **FR-003**: Each row MUST show up to 20 movies using the shared movie card with the "Add to Library" and "In Library" behavior of the Search results.
- **FR-004**: Rows MUST scroll horizontally by swipe, wheel, or trackpad, and MUST show left and right arrow buttons on wide screens.
- **FR-005**: Each row MUST load, fail, and retry independently.
- **FR-006**: The system MUST NOT call TMDB for the library page, the home page, or search results because of this feature.
- **FR-007**: The system MUST expose an endpoint that returns the movies of one collection with the in-library flag; an unknown collection MUST return 404 and a TMDB failure MUST return 503.
- **FR-008**: Collection requests MUST NOT include an adult-content filter, consistent with `001-movie-library-mvp` FR-042.
- **FR-009**: The TMDB credentials MUST stay on the server.
- **FR-010**: All text MUST be in English and the TMDB attribution MUST stay visible.

### Key Entities

- **Collection**: A named, fixed list definition (key, title, how TMDB selects its movies). Not stored in the database.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A user sees at least one populated row within the time TMDB answers a single request, without typing a query.
- **SC-002**: A user can add a movie from a row in two actions or fewer (scroll to it, add).
- **SC-003**: One failed row never prevents the other rows or the search form from working.
- **SC-004**: At 360 px, 768 px, and 1280 px the page has no horizontal page scrolling; only the rows scroll sideways.

## Assumptions

- The collections list is fixed in this version; users cannot add or reorder rows.
- "New Releases" means movies currently in cinemas according to TMDB.
- Genre rows are ordered by popularity and require a minimum number of votes so that obscure titles are not shown.
- No database or migration changes are needed.
