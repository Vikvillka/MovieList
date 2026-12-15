import { useEffect, useState } from 'react'
import { ApiError } from '../../api/apiClient'
import { listLibraryMovies, type LibraryMovie } from '../../api/libraryApi'
import { useDebouncedValue } from '../../shared/useDebouncedValue'
import { LibraryFilters } from './LibraryFilters'

const SEARCH_DEBOUNCE_MS = 300

interface LibraryQueryState {
  status: string
  q: string
  sort: string
}

interface LoadedLibrary {
  query: LibraryQueryState
  movies: LibraryMovie[]
}

export function LibraryPage() {
  const [search, setSearch] = useState('')
  const debouncedSearch = useDebouncedValue(search, SEARCH_DEBOUNCE_MS)
  const [status, setStatus] = useState('all')
  const [sort, setSort] = useState('added_desc')
  const [loaded, setLoaded] = useState<LoadedLibrary | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    // Ignore responses for queries that were replaced before they finished.
    let ignore = false
    listLibraryMovies({ status, q: debouncedSearch, sort })
      .then((movies) => {
        if (!ignore) {
          setLoaded({ query: { status, q: debouncedSearch, sort }, movies })
          setError(null)
        }
      })
      .catch((err: unknown) => {
        if (!ignore) {
          setError(err instanceof ApiError ? err.detail : 'Could not load your library. Try again.')
        }
      })
    return () => {
      ignore = true
    }
  }, [status, debouncedSearch, sort])

  const isCurrent =
    loaded !== null &&
    loaded.query.status === status &&
    loaded.query.q === debouncedSearch &&
    loaded.query.sort === sort

  return (
    <section>
      <h1>Library</h1>
      <LibraryFilters
        search={search}
        status={status}
        sort={sort}
        onSearchChange={setSearch}
        onStatusChange={setStatus}
        onSortChange={setSort}
      />
      {error && <p role="alert">{error}</p>}
      {!error && !isCurrent && <p>Loading...</p>}
      {!error && isCurrent && loaded.movies.length === 0 && (
        <p>No movies match your search or filters.</p>
      )}
      {!error && isCurrent && loaded.movies.length > 0 && (
        <ul>
          {loaded.movies.map((movie) => (
            <li key={movie.id}>
              {movie.title} ({movie.status === 'watched' ? 'Watched' : 'Want to Watch'})
              {movie.personalRating !== null && ` - rated ${movie.personalRating}/10`}
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}
