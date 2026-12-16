# Feature Specification: MovieList UI Redesign

**Feature Branch**: `002-ui-redesign`

**Created**: 2026-12-16

**Status**: Draft

**Input**: User description: "Redesign the MovieList application: shared sidebar layout, dark cinematic theme, Home, Search, and Library pages with consistent poster cards, responsive behavior. Visual reference: `movieList.png` in the repository root."

## Clarifications

### Session 2026-12-16

- Q: The reference shows a Watching status; the MVP supports only Want to Watch and Watched. → A: Keep two statuses. Watching is removed from filters, statistics, and cards.
- Q: Which image is used in the Home hero? → A: A blurred collage of posters from the user's library. No invented or stock images. An empty library shows a dark gradient with a violet accent.
- Q: Which items from the reference are dropped because the product has no data or behavior for them? → A: User avatar, theme toggle, notifications, Settings navigation item, "Most Relevant" sort on Search, and the duplicated Library navigation item.
- Q: What is the hero button? → A: "Discover Movies", linking to `/search`.
- Q: Does the Library page have an "Add Movie" button? → A: Yes, it links to `/search`.
- Q: Does the Library page paginate? → A: No. All matching movies are shown in one grid.
- Q: Does Home show the full collection grid? → A: Yes, as in the reference: a collection section with local search, status filter, and sort, defaulting to Recently Added. This overrides the earlier note to avoid duplicating Library on Home and is an approved decision.
- Q: Which actions appear on a library card? → A: None. Clicking the card opens the movie details view, where status, rating, note, and removal are managed.
- Q: Which mobile navigation is used? → A: A bottom bar with Home, Search, and Library.

### Session 2026-12-16 (details page review)

- Q: How is the personal rating set on the library movie details page? → A: A row of ten buttons (1 to 10); one click saves, clicking the current rating clears it. The text field and the Save and Clear buttons are removed. Invalid values cannot be entered.
- Q: How is the status changed? → A: Two segmented buttons, Want to Watch and Watched, saved immediately.
- Q: What is shown for the rating when the status is Want to Watch? → A: The rating buttons are hidden and the text "Ratings require the Watched status." is shown.
- Q: What is the page layout? → A: Poster on the left; on the right the title, year, runtime, genres, TMDB rating, status, personal rating, and note; overview below; removal is a small secondary action at the bottom.

## Scope

In scope: visual and layout redesign of the existing screens, plus a Recently Added default ordering on Home. No new product features, data fields, or backend changes. Existing rules from `001-movie-library-mvp` (statuses, rating rules, duplicates, TMDB attribution, English-only text) remain in force.

Out of scope: Settings page, user accounts, theme switching, notifications, a Watching status, library pagination, search sorting.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Consistent shell and navigation (Priority: P1)

The user sees the same dark cinematic layout on every page and moves between Home, Search, and Library through a persistent sidebar (desktop) or a bottom bar (mobile). The current page is highlighted.

**Why this priority**: Every other page depends on the shared layout.

**Independent Test**: Open each route, confirm the shell, the highlighted item, and navigation to the other two pages.

**Acceptance Scenarios**:

1. **Given** a desktop viewport, **When** any page is open, **Then** a sidebar shows the MovieList logo and links to Home (`/`), Search (`/search`), and Library (`/library`).
2. **Given** the user is on a route, **When** the page is shown, **Then** the matching navigation item is visually highlighted and the others are not.
3. **Given** a mobile viewport, **When** any page is open, **Then** the sidebar is replaced by a bottom bar with Home, Search, and Library.
4. **Given** a movie details page is open, **When** the user looks at the navigation, **Then** the section the user came from (Search or Library) stays highlighted.
5. **Given** any page that shows TMDB data, **When** it is displayed, **Then** the TMDB attribution notice is visible.

---

### User Story 2 - Discover movies and add them (Priority: P1)

The user searches TMDB and browses results as a poster grid, adds a movie directly from a card, and sees which results are already in the library.

**Why this priority**: Adding movies is the core action.

**Independent Test**: Search for a title, add a result from its card, and confirm the card changes to "In Library".

**Acceptance Scenarios**:

1. **Given** the Search page, **When** it loads, **Then** a prominent search input is visible.
2. **Given** a submitted query, **When** results arrive, **Then** they are shown in a responsive poster grid with poster, title, release year, TMDB rating, and a short overview that does not crowd the card.
3. **Given** a result not in the library, **When** the user selects "Add to Library", **Then** the movie is added and the card shows "In Library" with success feedback.
4. **Given** a result already in the library, **When** it is shown, **Then** it displays "In Library" and no add action.
5. **Given** a result card, **When** the user clicks the card, **Then** the TMDB movie details view opens.
6. **Given** a search in progress, **When** waiting for TMDB, **Then** a loading state is shown; if there are no results, an empty state is shown; if TMDB fails, an error state with the manual-add path is shown.
7. **Given** more results exist, **When** the user selects "Load more", **Then** the next page of results is appended.
8. **Given** an empty or whitespace-only query, **When** submitted, **Then** it is rejected with a message and TMDB is not called.
9. **Given** a failed add, **When** the response arrives, **Then** an error message is shown and the card does not show "In Library".

---

### User Story 3 - Manage the library (Priority: P1)

The user opens My Library to browse, search, filter, and sort their movies in a poster grid and opens any movie to manage it.

**Why this priority**: The library is the main value of the product.

**Independent Test**: With several movies of different statuses, search, filter, and sort, then open a card to reach details.

**Acceptance Scenarios**:

1. **Given** the Library page, **When** it loads, **Then** it shows the heading "My Library", a short subtitle, the total movie count, and an "Add Movie" button linking to `/search`.
2. **Given** a library, **When** the user types in the local search, **Then** matching movies are shown without any TMDB request.
3. **Given** the status filters All Movies, Want to Watch, and Watched, **When** one is selected, **Then** the grid shows only that status and the selected filter is highlighted.
4. **Given** the sort control, **When** an option is selected, **Then** the grid is ordered using the sort options defined in `001-movie-library-mvp`.
5. **Given** any card, **When** it is shown, **Then** it displays status; TMDB rating and personal rating are shown separately and each only when available.
6. **Given** a card, **When** the user clicks it, **Then** the library movie details view opens.
7. **Given** an empty library, **When** the page loads, **Then** an empty state with a link to Search is shown.
8. **Given** filters that match nothing, **When** the grid would be empty, **Then** a no-matches state is shown.
9. **Given** TMDB is unavailable, **When** the user uses the Library page, **Then** everything works and no TMDB error appears.

---

### User Story 4 - Home overview (Priority: P2)

The user lands on Home to see a cinematic summary of the collection, key statistics, and the collection grid.

**Why this priority**: Adds overview and polish; depends on the shell and cards.

**Independent Test**: With a populated library, open Home and verify the hero, statistics, and the collection grid.

**Acceptance Scenarios**:

1. **Given** Home, **When** it loads, **Then** a hero shows the heading "My Movie Collection", a short welcome text, and a "Discover Movies" button linking to `/search`.
2. **Given** a library with posters, **When** the hero is shown, **Then** its background is a blurred collage of those library posters.
3. **Given** an empty library, **When** the hero is shown, **Then** a dark gradient with a violet accent replaces the collage.
4. **Given** Home, **When** statistics are shown, **Then** they display Total Movies, Want to Watch, Watched, and Average Rating; average rating shows "Not available" when no rated Watched movies exist.
5. **Given** Home, **When** the collection section is shown, **Then** it offers local search, status filter, and sort, with Recently Added (newest first) selected by default, and a link to the full Library page.
6. **Given** an empty library, **When** Home is shown, **Then** an empty state encourages adding the first movie.

---

### User Story 5 - Consistent movie cards and placeholders (Priority: P2)

The same card component is used on Home, Search, and Library, with a stable 2:3 poster area.

**Why this priority**: Consistency across pages is a stated design goal.

**Independent Test**: Render the card with full data and with missing data on each page.

**Acceptance Scenarios**:

1. **Given** any card, **When** shown, **Then** the poster uses a 2:3 aspect ratio, followed by title and release year.
2. **Given** a movie without a poster, **When** its card is shown, **Then** a consistent placeholder of the same size is shown.
3. **Given** a movie without a year or rating, **When** shown, **Then** the missing item is omitted.
4. **Given** a library movie with a personal rating, **When** shown, **Then** the personal rating appears as a value out of 10, separate from the TMDB rating.
5. **Given** posters, **When** displayed, **Then** only real TMDB poster images are used.

---

### User Story 6 - Responsive layout (Priority: P2)

All three pages work without horizontal page overflow on desktop, tablet, and mobile.

**Why this priority**: Required quality bar for the redesign.

**Independent Test**: View each page at desktop, tablet, and mobile widths.

**Acceptance Scenarios**:

1. **Given** a desktop viewport, **When** a page is shown, **Then** a persistent sidebar and a multi-column poster grid are used.
2. **Given** a tablet viewport, **When** a page is shown, **Then** navigation is compact and the grid has fewer columns.
3. **Given** a mobile viewport, **When** a page is shown, **Then** a bottom bar is used, the grid has two columns, and search and filters fit the screen.
4. **Given** any viewport, **When** a page is shown, **Then** the page has no horizontal scrolling.

---

### User Story 7 - Concise movie details with quick rating (Priority: P2)

The user opens a library movie and sees a compact page where the status and the personal rating are set with one click each.

**Why this priority**: Rating and status are the most frequent actions on this page.

**Independent Test**: Open a library movie, switch it to Watched, rate it, change the rating, clear it, and switch back to Want to Watch.

**Acceptance Scenarios**:

1. **Given** a library movie details page, **When** it loads, **Then** the poster is on the left and the title, year, runtime, genres, TMDB rating, status, personal rating, and note are grouped on the right, with the overview below.
2. **Given** the status buttons, **When** the user selects the other status, **Then** it is saved immediately and the selected button is highlighted.
3. **Given** a Watched movie, **When** the user selects a number from 1 to 10, **Then** the rating is saved immediately and that number is highlighted.
4. **Given** a Watched movie with a rating, **When** the user selects the highlighted number again, **Then** the rating is removed and the movie stays Watched.
5. **Given** a Want to Watch movie, **When** the page is shown, **Then** the rating buttons are hidden and the text "Ratings require the Watched status." is shown.
6. **Given** a Watched movie with a rating, **When** the user changes the status to Want to Watch, **Then** the rating is removed.
7. **Given** a failed save, **When** the response arrives, **Then** an error is shown and the previous status and rating remain displayed.
8. **Given** the page, **When** the user wants to remove the movie, **Then** a small secondary "Remove from library" action opens the existing confirmation dialog.

---

### Edge Cases

- Library with a very long title: the title is truncated to a fixed number of lines on the card and fully shown on the details view.
- Home or Library with up to 500 movies: all cards are shown without pagination and the page remains usable.
- Search card for a movie without overview: the overview line is omitted.
- Search card for a movie without a release year: the year is omitted.
- Poster image fails to load: the placeholder is shown.
- Unknown route: a simple not-found message with a link to Home.
- Fewer than 12 movies for the hero collage: the collage uses the available posters.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The application MUST use a shared layout on all pages with a dark cinematic theme, subtle violet accents, rounded cards, and readable typography.
- **FR-002**: On desktop the application MUST show a persistent sidebar with the MovieList logo and links to Home (`/`), Search (`/search`), and Library (`/library`); there MUST be no Settings item and no duplicate items.
- **FR-003**: The application MUST highlight the active navigation item and keep the current route when the page is reloaded.
- **FR-004**: On mobile the application MUST replace the sidebar with a bottom bar containing Home, Search, and Library; on tablet navigation MUST be compact.
- **FR-005**: Home, Search, and Library MUST be separate routable pages.
- **FR-006**: Home MUST show a hero with the heading "My Movie Collection", a short welcome text, and a "Discover Movies" action linking to `/search`.
- **FR-007**: The Home hero background MUST be a blurred collage of real library posters, or a dark violet gradient when the library has no posters.
- **FR-008**: Home MUST show statistics for Total Movies, Want to Watch, Watched, and Average Rating, using the rules of `001-movie-library-mvp` FR-033 and FR-034.
- **FR-009**: Home MUST show a collection section with local search, status filter, and sort, defaulting to date added (newest first), plus a link to the Library page.
- **FR-010**: Home MUST show an empty state when the library is empty.
- **FR-011**: Search MUST show a prominent search input and results as a responsive poster grid with poster, title, release year, TMDB rating, and a short overview.
- **FR-012**: Search cards MUST offer "Add to Library" for movies not in the library and an "In Library" state for movies already added.
- **FR-013**: Search MUST provide loading, empty, and error states, a "Load more" control for further pages, and the manual-add path when no results exist or TMDB is unavailable.
- **FR-014**: Search MUST NOT offer a sort control.
- **FR-015**: Library MUST show the heading "My Library", a subtitle, the total movie count, and an "Add Movie" button linking to `/search`.
- **FR-016**: Library MUST provide local search, status filters (All Movies, Want to Watch, Watched), and the sort options of `001-movie-library-mvp` FR-029.
- **FR-017**: Library MUST show all matching movies in one responsive grid without pagination.
- **FR-018**: Library MUST show empty-library and no-matches states and MUST work without TMDB.
- **FR-019**: All movie cards MUST use one shared design with a 2:3 poster, title, release year, status where applicable, TMDB rating when available, and personal rating when available, each rating shown separately.
- **FR-020**: Movie cards MUST show a consistent placeholder when a poster is missing or fails to load.
- **FR-021**: Library and Home cards MUST NOT contain action buttons; clicking a card MUST open the movie details view.
- **FR-022**: The application MUST use only real TMDB poster images and MUST NOT use generated or unrelated stock images.
- **FR-023**: The application MUST show clear loading, success, and error feedback for add, update, and remove operations.
- **FR-024**: All pages MUST be usable on desktop, tablet, and mobile without horizontal page overflow, with a two-column poster grid on mobile.
- **FR-025**: The application MUST keep the TMDB attribution visible on pages that show TMDB data and MUST keep all text in English.
- **FR-026**: The application MUST NOT show a Watching status anywhere.
- **FR-027**: The movie details views (TMDB and library) MUST adopt the same visual theme and keep their existing behavior, except as changed by FR-028 to FR-031.
- **FR-028**: The library movie details page MUST show the poster on the left and the title, year, runtime, genres, TMDB rating, status, personal rating, and note on the right, with the overview below.
- **FR-029**: The status MUST be changed with two segmented buttons (Want to Watch, Watched) that save immediately.
- **FR-030**: The personal rating MUST be set with ten buttons (1 to 10) that save immediately; selecting the current rating MUST clear it; the buttons MUST be hidden for Want to Watch with the text "Ratings require the Watched status." shown instead. The rules of `001-movie-library-mvp` FR-018 to FR-021 remain in force.
- **FR-031**: The removal action MUST be a small secondary action and MUST keep the confirmation dialog.

### Key Entities *(include if feature involves data)*

No new data. The redesign reuses Library Movie, Watching Status, and Personal Rating from `001-movie-library-mvp`.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A user can move between Home, Search, and Library in one click from any page, and the current page is always identifiable.
- **SC-002**: A user can add a movie from a Search card in two actions or fewer (type a query, add).
- **SC-003**: At 360 px, 768 px, and 1280 px viewport widths, all three pages show no horizontal scrolling.
- **SC-004**: 100% of cards use the same visual component and the 2:3 poster ratio.
- **SC-005**: All existing automated tests continue to pass, and new tests cover the shell, cards, and each page state.
- **SC-006**: Library search, filtering, and sorting remain within 1 second for 500 movies.

## Assumptions

- The reference image `movieList.png` is the visual direction; where it conflicts with this specification, this specification wins.
- No backend or database changes are required.
- Home shows the whole collection in the grid without pagination, as the Library does.
- The "Recently Added" order is the existing date-added newest-first sort.
- Tablet breakpoint behavior (compact navigation, fewer columns) follows common breakpoints chosen during planning.
- Dark theme only; there is no theme toggle.
