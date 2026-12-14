# Feature Specification: MovieList Personal Movie Library (MVP)

**Feature Branch**: `001-movie-library-mvp`

**Created**: 2026-12-11

**Status**: Draft

**Input**: User description: "MovieList MVP: personal movie library with TMDB search, watching statuses, personal ratings, library search, filtering, sorting, and statistics"

## Clarifications

### Session 2026-12-11

- Q: Should the title and year of user-entered movies be editable after saving, or fixed? → A: All fields of user-entered movies are editable; TMDB-sourced fields stay locked.
- Q: Should a TMDB movie and a user-entered movie with the same title and year be treated as duplicates? → A: Yes; a match in either direction is blocked.
- Q: In which language should the application interface be shown? → A: English only.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Add a TMDB movie to the library (Priority: P1)

The user searches for a movie by title, opens a result to view its details, and adds it to the personal library. The movie is saved with the status Want to Watch.

**Why this priority**: Adding movies is the core action; without it the library has no content.

**Independent Test**: Search for a known title, open a result, add it, and verify it appears in the library with status Want to Watch.

**Acceptance Scenarios**:

1. **Given** the user is on the search page, **When** they enter a title and submit, **Then** matching movies are shown with title, original title, release year, poster, short overview, and TMDB rating where available.
2. **Given** search results are shown, **When** the user selects a movie, **Then** a details view shows title, original title (if different), release year, overview, poster, genres, runtime, TMDB rating, and TMDB ID, with missing values handled as described in the Edge Cases.
3. **Given** a movie details view, **When** the user adds the movie, **Then** it appears in the library with status Want to Watch.
4. **Given** the user submits an empty or whitespace-only search, **When** the search runs, **Then** the search is rejected with a message and no request is sent to TMDB.
5. **Given** a search returns no movies, **When** results are shown, **Then** an empty-results message is displayed.

---

### User Story 2 - Manage watching status and personal rating (Priority: P1)

The user changes a movie's status between Want to Watch and Watched, and rates watched movies with a whole number from 1 to 10. Changing a Watched movie back to Want to Watch removes its personal rating.

**Why this priority**: Status and rating management define the personal value of the library.

**Independent Test**: Change a movie to Watched, assign a rating, change it back to Want to Watch, and verify the rating is removed.

**Acceptance Scenarios**:

1. **Given** a movie with status Want to Watch, **When** the user attempts to set a personal rating, **Then** the rating is not accepted and the user is told that ratings require the Watched status.
2. **Given** a movie with status Want to Watch, **When** the user changes its status to Watched, **Then** the status is updated and the user can assign a personal rating.
3. **Given** a Watched movie with a personal rating, **When** the user changes its status to Want to Watch, **Then** the status is updated and the personal rating is removed.
4. **Given** a Watched movie, **When** the user enters a rating of 0, 11, 7.5, or a non-numeric value, **Then** the value is rejected with a message and the existing rating is unchanged.
5. **Given** a Watched movie with a rating, **When** the user enters a different valid rating, **Then** the rating is updated.
6. **Given** a Watched movie with a rating, **When** the user removes the rating, **Then** the movie stays Watched and has no personal rating.

---

### User Story 3 - Browse, search, filter, and sort the library (Priority: P2)

The user finds movies in their library by searching titles, filtering by status, and sorting the list. Library operations work without contacting TMDB.

**Why this priority**: Makes a growing library usable; depends on User Story 1 data.

**Independent Test**: Add several movies with different statuses and ratings, then combine search, filter, and sort and verify the displayed list.

**Acceptance Scenarios**:

1. **Given** a library with several movies, **When** the user types part of a title in any letter case, **Then** only movies whose title or original title contains that text are shown.
2. **Given** a search query and the status filter Watched, **When** both are applied, **Then** only Watched movies matching the query are shown.
3. **Given** the status filter is set to All, Want to Watch, or Watched, **When** it is changed, **Then** the list updates to match the selected status.
4. **Given** the sort options Title (A-Z), Title (Z-A), Release year (newest first), Release year (oldest first), Personal rating (highest first), and Date added (newest first), **When** each is selected, **Then** the list is ordered accordingly.
5. **Given** sorting by year or personal rating, **When** movies lack a year or a personal rating, **Then** those movies appear at the end of the list in either direction.
6. **Given** movies with equal primary sort values, **When** the list is sorted, **Then** ties are ordered by date added, newest first.
7. **Given** no movies match the search and filter, **When** the list is shown, **Then** a no-matches message is displayed.
8. **Given** the library, **When** the user searches or filters, **Then** no request is sent to TMDB.

---

### User Story 4 - Add a movie manually (Priority: P2)

When TMDB has no matching movie or TMDB is unavailable, the user enters the movie's details manually and adds it to the library with status Want to Watch.

**Why this priority**: Keeps the library usable when TMDB cannot provide a movie; relies on the same library rules as User Story 1.

**Independent Test**: Simulate a search with no TMDB match, enter the required fields manually, and verify the movie appears in the library with status Want to Watch and is marked as user-entered.

**Acceptance Scenarios**:

1. **Given** a search returns no matching movie, **When** the user chooses to add manually, **Then** a form is shown for the required fields.
2. **Given** TMDB is unavailable, **When** the user chooses to add manually, **Then** the form is shown and the movie can be saved without TMDB data.
3. **Given** the form is submitted without a title or release year, **When** the user saves, **Then** saving is blocked and the missing fields are indicated.
4. **Given** valid required fields, **When** the user saves, **Then** the movie is added with status Want to Watch and marked as user-entered.

---

### User Story 5 - Duplicate prevention (Priority: P2)

The user cannot add the same movie twice. A TMDB movie is identified by its TMDB ID; a user-entered movie is identified by its normalized title and release year.

**Why this priority**: Required by the data integrity rules; affects both add paths.

**Independent Test**: Add a movie, then attempt to add it again through search and through manual entry, and verify that no duplicate is created.

**Acceptance Scenarios**:

1. **Given** a TMDB movie is already in the library, **When** the user attempts to add it again, **Then** the user sees a message that the movie is already in the library and no duplicate is created.
2. **Given** a user-entered movie "Dune" with year 2021 is in the library, **When** the user adds another movie with the same title (ignoring letter case and extra spaces) and year, **Then** the addition is rejected with a message and no duplicate is created.
3. **Given** a movie was removed from the library, **When** the user adds it again, **Then** the addition succeeds and the date added is the time of re-adding.

---

### User Story 6 - Library statistics (Priority: P2)

The user sees statistics for the library on the main page: total movies, counts per status, and the average personal rating of rated Watched movies.

**Why this priority**: Provides an overview of the collection; derived from User Stories 1, 2, and 4.

**Independent Test**: Add, rate, change, and remove movies and verify the displayed statistics match the library contents.

**Acceptance Scenarios**:

1. **Given** a library with movies in both statuses, **When** the main page is shown, **Then** it displays the total count, the Want to Watch count, and the Watched count.
2. **Given** Watched movies with and without ratings, **When** the average is shown, **Then** only rated Watched movies are included and the value is rounded to one decimal place.
3. **Given** a library with no Watched movies that have ratings, **When** the average is shown, **Then** it displays a not-available indicator instead of zero.
4. **Given** the library is empty, **When** the main page is shown, **Then** an empty-state message encourages the user to add the first movie.
5. **Given** a movie is added, removed, re-statused, or rated, **When** the main page is next shown, **Then** the statistics reflect the change.

---

### User Story 7 - Edit personal data and remove movies (Priority: P2)

The user opens a movie's details to change its status, set or change its personal rating, edit its personal note, or remove it from the library after confirming the removal.

**Why this priority**: Completes the management of library entries.

**Independent Test**: Open a movie, edit the note and rating, remove the movie after confirmation, and verify it no longer appears in the library while TMDB data is unchanged.

**Acceptance Scenarios**:

1. **Given** a movie details view, **When** the user edits the personal note and saves, **Then** the note is stored and displayed.
2. **Given** a movie details view, **When** the user attempts to edit TMDB-sourced fields such as title, overview, or genres, **Then** those fields cannot be edited.
3. **Given** a movie in the library, **When** the user chooses to remove it, **Then** a confirmation dialog is shown before removal.
4. **Given** the confirmation dialog, **When** the user confirms, **Then** the movie is removed from the library and nothing is removed from TMDB.
5. **Given** the confirmation dialog, **When** the user cancels, **Then** the movie remains in the library unchanged.
6. **Given** a removal or update fails because of a storage error, **When** the failure occurs, **Then** the user is told the operation failed and the library is not shown as changed.

---

### Edge Cases

- A TMDB poster is missing: a placeholder image is shown in place of the poster.
- A TMDB overview is missing or blank: no description block is shown.
- A TMDB release date is missing: the year is omitted, not shown as an invalid value.
- A TMDB rating is missing: the rating is omitted from the display.
- A TMDB runtime or genres are missing: those items are omitted from the details view.
- TMDB is unavailable, times out, or returns an error during search or details retrieval: the user sees an understandable error; existing library data remains available.
- TMDB is unavailable when the user adds a movie found in search: the user is told the movie cannot be added right now, or may use the manual add path (User Story 4).
- A user-entered movie has no poster, overview, genres, runtime, or TMDB rating: these are optional and the movie is still saved.
- A search query contains only spaces: the search is rejected before any TMDB request.
- A search has more than one page of results: the first 20 results are shown and a "Load more" control retrieves the next 20.
- TMDB returns adult-content results: they are shown without filtering.
- The user removes a movie and re-adds it: the addition succeeds as a new library entry.
- The user edits the title or year of a user-entered movie so that it matches another entry: the edit is rejected with a message and no change is saved.
- A movie is re-statused from Watched to Want to Watch while having a rating: the rating is removed.
- A movie is re-statused from Want to Watch to Watched: no rating is assigned automatically.
- Sorting by personal rating with no rated movies: the list order is by title A-Z as the secondary order.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: System MUST allow the user to search TMDB by movie title.
- **FR-002**: System MUST reject search input that is empty or contains only whitespace, without sending a request to TMDB.
- **FR-003**: System MUST display search results with title, original title, release year, poster, short overview, and TMDB rating when available.
- **FR-004**: System MUST load search results in pages of 20, with a "Load more" control for additional results.
- **FR-005**: System MUST display a movie details view with title, original title (if different), release year, overview, poster, genres, runtime, TMDB rating, and TMDB ID.
- **FR-006**: System MUST show a placeholder when a poster is unavailable, and MUST omit empty overviews, invalid years, and missing ratings.
- **FR-007**: System MUST identify TMDB-sourced movies by their TMDB ID.
- **FR-008**: System MUST allow the user to add a TMDB movie to the library.
- **FR-009**: System MUST allow the user to add a movie manually when TMDB has no matching movie or TMDB is unavailable.
- **FR-010**: Manually added movies MUST require a title and a release year; all other fields are optional.
- **FR-011**: System MUST mark manually added movies as user-entered.
- **FR-012**: System MUST assign the status Want to Watch to every newly added movie.
- **FR-013**: System MUST support exactly two watching statuses: Want to Watch and Watched.
- **FR-014**: System MUST NOT allow a movie to exist in the library more than once.
- **FR-015**: System MUST detect duplicates by TMDB ID for TMDB-sourced movies, and by normalized title (ignoring letter case and extra spaces) plus release year across both sources. A TMDB movie and a user-entered movie with the same normalized title and year are duplicates.
- **FR-016**: System MUST display an explanatory message and create no record when a duplicate is attempted.
- **FR-017**: System MUST allow the user to change a movie's status between Want to Watch and Watched at any time.
- **FR-018**: System MUST allow a personal rating only for movies with status Watched.
- **FR-019**: System MUST accept personal ratings only as whole numbers from 1 to 10.
- **FR-020**: System MUST allow the user to add, change, and remove a personal rating for a Watched movie.
- **FR-021**: System MUST remove a movie's personal rating when its status changes from Watched to Want to Watch.
- **FR-022**: System MUST store and display personal ratings separately from TMDB ratings.
- **FR-023**: System MUST allow the user to add, edit, and remove an optional personal note for any movie in the library.
- **FR-024**: System MUST allow the user to edit all fields of user-entered movies, re-applying the duplicate check of FR-015 on save. System MUST NOT allow the user to edit TMDB-sourced movie fields.
- **FR-025**: System MUST allow the user to remove a movie from the library only after confirming the removal.
- **FR-026**: System MUST NOT change or remove any TMDB data when a movie is removed from the library.
- **FR-027**: System MUST allow the user to search the library by title and original title, using case-insensitive partial matching.
- **FR-028**: System MUST allow filtering the library by All, Want to Watch, or Watched, combinable with the library search.
- **FR-029**: System MUST allow sorting the library by Title (A-Z), Title (Z-A), Release year (newest first), Release year (oldest first), Personal rating (highest first), and Date added (newest first).
- **FR-030**: System MUST place movies without a release year or without a personal rating at the end of the list for year and rating sorts, in either direction.
- **FR-031**: System MUST order ties in any sort by date added, newest first, except when sorting by personal rating and no movie in the library has a personal rating, where ties are ordered by title A-Z.
- **FR-032**: System MUST perform library search, filtering, and sorting without sending requests to TMDB.
- **FR-033**: System MUST display the total number of movies, the number of Want to Watch movies, the number of Watched movies, and the average personal rating of rated Watched movies, rounded to one decimal place.
- **FR-034**: System MUST exclude unrated movies from the average personal rating and show a not-available indicator when no such movies exist.
- **FR-035**: System MUST show an empty-state message on the main page when the library is empty.
- **FR-036**: System MUST persist the library, statuses, ratings, notes, and TMDB metadata snapshots across application restarts.
- **FR-037**: System MUST keep the library and its management available when TMDB is unavailable.
- **FR-038**: System MUST show an understandable error message for TMDB unavailability, timeouts, and API errors.
- **FR-039**: System MUST NOT present a failed add, update, or removal as successful.
- **FR-040**: System MUST display TMDB attribution and branding according to TMDB's current guidelines.
- **FR-041**: System MUST NOT expose TMDB credentials to the user interface.
- **FR-042**: System MUST NOT include adult-content filtering in TMDB search results.
- **FR-043**: System MUST display all user interface text in English.

### Key Entities *(include if feature involves data)*

- **Library Movie**: A movie in the personal library. Attributes: source (TMDB or user-entered), TMDB ID (TMDB-sourced only), title, original title, release year, poster reference, overview, genres, runtime, TMDB rating, watching status, personal rating (optional), personal note (optional), date added. Exactly one per movie in the library.
- **Watching Status**: One of Want to Watch or Watched. Every Library Movie has exactly one status.
- **Personal Rating**: A whole number from 1 to 10, present only for Watched movies, separate from the TMDB rating.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A user can find a movie through search and add it to the library in under 1 minute.
- **SC-002**: 100% of duplicate add attempts are rejected with an explanatory message and create no second entry.
- **SC-003**: 100% of status changes from Watched to Want to Watch remove the movie's personal rating.
- **SC-004**: Users can browse, search, filter, and sort their library while TMDB is unavailable, with 100% of these actions completing without any TMDB-dependent error.
- **SC-005**: Library search, filtering, and sorting results appear within 1 second for a library of up to 500 movies.
- **SC-006**: 100% of displayed statistics match the library contents after each add, remove, status change, or rating change.
- **SC-007**: 100% of failed add, update, and removal operations are reported to the user as failures.

## Assumptions

- The MVP serves a single user; no sign-in or multi-user behavior is included.
- The application is used locally or in a single-user deployment.
- The first page of TMDB results contains up to 20 movies and the next pages are loaded on request.
- Adult-content results from TMDB are shown without filtering, as confirmed by the product owner.
- The Watching status from the original brief is removed; only Want to Watch and Watched exist, as confirmed by the product owner.
- The personal note is an optional free-text field, added to the MVP as confirmed by the product owner.
- Manually added movies have all their fields entered by the user, and all of these fields can be edited after saving; TMDB-sourced fields cannot be edited.
- A user-entered movie and a TMDB movie with the same normalized title and year are duplicates; the second addition is rejected.
- Re-adding a removed movie creates a new entry with a new date added.
- The sorting order for ties is date added, newest first, as confirmed by the product owner. The exception for personal rating sort with no rated movies (title A-Z) is also confirmed by the product owner.
- Latency target of 1 second for library operations is a reasonable default for a small local library.
- Movies with equal values for personal rating sort are ordered as described in FR-031.
