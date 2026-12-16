import { useEffect, useState } from 'react'
import { ApiError } from '../../api/apiClient'
import { listLibraryMovies, type LibraryListParams, type LibraryMovie } from '../../api/libraryApi'

interface LoadedLibrary {
  params: LibraryListParams
  movies: LibraryMovie[]
}

export interface LibraryListState {
  movies: LibraryMovie[]
  loading: boolean
  error: string | null
}

export function useLibraryList(params: LibraryListParams): LibraryListState {
  const { status, q, sort } = params
  const [loaded, setLoaded] = useState<LoadedLibrary | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    // Ignore responses for queries that were replaced before they finished.
    let ignore = false
    listLibraryMovies({ status, q, sort })
      .then((movies) => {
        if (!ignore) {
          setLoaded({ params: { status, q, sort }, movies })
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
  }, [status, q, sort])

  const isCurrent =
    loaded !== null &&
    loaded.params.status === status &&
    loaded.params.q === q &&
    loaded.params.sort === sort

  return {
    movies: isCurrent ? loaded.movies : [],
    loading: !isCurrent && error === null,
    error,
  }
}
