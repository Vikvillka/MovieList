# MovieList

A personal movie library. Search TMDB, build your own collection, mark movies as Want to Watch or Watched, rate what you have seen, and keep notes. It runs on your machine and keeps working with your saved library even when TMDB is not reachable.

The project is also built end to end with [GitHub Spec Kit](https://github.com/github/spec-kit), a spec-driven workflow. See [Spec Kit in this project](#spec-kit-in-this-project).

## Screenshot

<p align="center">
  <img src="docs/screenshots/overview.png" alt="MovieList: Home with statistics and collection, Search with movie collections, and My Library with status filters" width="900">
</p>

Home shows the collection overview, Search is a poster-based discovery page, and Library is the place to manage your movies.

## Features

- **Discover:** search TMDB by title, or browse scrollable collections (Top Rated, New Releases, Thriller, Horror, Drama, Comedy, Sci-Fi, Action, Animation) when the search box is empty.
- **Add in one click:** add a movie to the library straight from a search result or a collection card. Movies already in the library are marked **In Library**.
- **Manual entry:** add a movie yourself with a title and a year when TMDB has no match.
- **Statuses and ratings:** switch a movie between **Want to Watch** and **Watched** and set a personal rating from 1 to 10 with one click, kept separate from the TMDB rating.
- **Notes:** keep a personal note for every movie.
- **Library tools:** search inside your library, filter by status, and sort by title, year, personal rating or date added.
- **No duplicates:** the same movie is never added twice, by TMDB id or by title and year.
- **Statistics:** total movies, Want to Watch, Watched and the average personal rating on the Home page.
- **Home page:** a hero built from your own library posters, statistic tiles, and your recently added collection.
- **Responsive design:** a dark cinematic theme with a sidebar on desktop, a compact menu on tablets and a bottom bar on phones.
- **Works without TMDB:** library browsing, filtering, sorting and editing never call TMDB.

## Tech stack

- **Backend:** ASP.NET Core Web API on .NET 10, EF Core with the Npgsql provider
- **Database:** PostgreSQL 16 or later
- **Frontend:** React 19, TypeScript, Vite, React Router
- **Movie data:** [TMDB API](https://www.themoviedb.org/documentation/api), called only from the backend
- **Tests:** xUnit (backend), Vitest and Testing Library (frontend)
- **Spec workflow:** GitHub Spec Kit

## Requirements

- .NET 10 SDK
- Node.js (current LTS) and npm
- PostgreSQL 16 or later installed locally
- A TMDB API Read Access Token (free, from your TMDB account settings)

## Setup

### 1. Database

Create an empty database named `movielist`:

```powershell
createdb -U postgres movielist
```

### 2. Secrets

The connection string and the TMDB token are stored in the .NET user secrets of the API project, not in repository files:

```powershell
cd backend/src/MovieList.Api
dotnet user-secrets set "ConnectionStrings:MovieList" "Host=localhost;Port=5432;Database=movielist;Username=postgres;Password=<password>"
dotnet user-secrets set "Tmdb:ReadAccessToken" "<your TMDB Read Access Token>"
```

The TMDB token stays on the server and is never sent to the browser.

### 3. Dependencies and migrations

From the repository root:

```powershell
npm ci --prefix frontend
dotnet restore backend/MovieList.sln
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project backend/src/MovieList.Api
```

## Run

In the first terminal, start the API on `http://localhost:5205`:

```powershell
cd backend/src/MovieList.Api
dotnet run --launch-profile http
```

In a second terminal, start the frontend:

```powershell
cd frontend
npm run dev
```

Open `http://localhost:5173`. The dev server proxies `/api` to the backend.

## Tests

```powershell
dotnet test backend/MovieList.sln
npm test --prefix frontend
```

- **Backend:** 158 tests run in memory with fakes for TMDB. No database, no Docker and no network are needed.
- **Frontend:** 123 component and API-client tests.
- The frontend suite also checks that the build contains no TMDB token.

## Project layout

```text
backend/
  src/MovieList.Api/
    Modules/Library/     Library rules, queries, statistics, endpoints
    Modules/Tmdb/        TMDB client, collections, search and details endpoints
    Infrastructure/      EF Core context, mapping, migrations
  tests/MovieList.UnitTests/
frontend/
  src/
    api/                 Typed API client
    features/            Home, Search, Library pages
    shared/              App shell, movie card, icons, details styles
  tests/
specs/                   Spec Kit features: spec, plan, tasks, contracts
.specify/                Spec Kit templates, scripts and constitution
.github/skills/          Spec Kit skills used by the AI assistant
docs/screenshots/        README images
```

## Spec Kit in this project

MovieList was built with GitHub Spec Kit: the behaviour of every feature is written down first, and the code follows the written plan.

- **Constitution:** `.specify/memory/constitution.md` fixes the project principles: modular features, explicit interfaces, test-first development, unit testing only, and simplicity. Every plan includes a Constitution Check against it.
- **One folder per feature:** each feature lives in `specs/<number>-<name>/` with a specification, a plan, a task list and, where needed, contracts and a quickstart.
- **A fixed order of work:** specify, plan, tasks, implement. Tests are written first and fail before the implementation, then pass.
- **Clarifications recorded in the spec:** product decisions, such as the two watching statuses, duplicate rules and the details-page layout, are written into the specification before coding.
- **Traceable tasks:** tasks are numbered, grouped by user story, and ticked off only after the related tests ran. Commits are small, follow Conventional Commits, and map to a logical stage.

| Feature | Scope | Tasks |
|---------|-------|-------|
| [001-movie-library-mvp](specs/001-movie-library-mvp/) | TMDB search, library, statuses, ratings, notes, duplicates, filters, statistics | 90 |
| [002-ui-redesign](specs/002-ui-redesign/) | Shared shell, Home, Search and Library pages, poster cards, concise details page with quick rating | 40 |
| [003-search-collections](specs/003-search-collections/) | Scrollable TMDB collections on the Search page | 9 |

The result is that the specs describe what the application does today, and the task lists and commits keep the history of how it got there.

## Attribution

This product uses the TMDB API but is not endorsed or certified by TMDB.

[![The Movie Database (TMDB)](https://www.themoviedb.org/assets/v4/logos/v2/blue_square_1-5bdc75aaebeb75dc7ae79426ddd9be3b2be1e342510f8202baf6bffa71d7f5c4.svg)](https://www.themoviedb.org/)
