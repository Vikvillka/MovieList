import { useState } from 'react'
import { ApiError } from '../../api/apiClient'
import { searchMovies, type TmdbSearchResult } from '../../api/tmdbApi'
import { SearchForm } from './SearchForm'
import { SearchResultCard } from './SearchResultCard'

export function SearchPage() {
  const [query, setQuery] = useState<string | null>(null)
  const [results, setResults] = useState<TmdbSearchResult[]>([])
  const [page, setPage] = useState(0)
  const [totalPages, setTotalPages] = useState(0)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)

  async function load(searchQuery: string, pageNumber: number) {
    setLoading(true)
    setError(null)
    try {
      const data = await searchMovies(searchQuery, pageNumber)
      setResults((previous) => (pageNumber === 1 ? data.results : [...previous, ...data.results]))
      setPage(data.page)
      setTotalPages(data.totalPages)
    } catch (err) {
      setError(err instanceof ApiError ? err.detail : 'Search failed. Try again.')
    } finally {
      setLoading(false)
    }
  }

  function handleSearch(nextQuery: string) {
    setQuery(nextQuery)
    void load(nextQuery, 1)
  }

  function handleLoadMore() {
    if (query !== null) {
      void load(query, page + 1)
    }
  }

  const showEmpty = query !== null && !loading && !error && results.length === 0

  return (
    <section>
      <h1>Search</h1>
      <SearchForm onSearch={handleSearch} disabled={loading} />
      {error && <p role="alert">{error}</p>}
      {showEmpty && <p>No movies found for &ldquo;{query}&rdquo;.</p>}
      <ul>
        {results.map((result) => (
          <li key={result.tmdbId}>
            <SearchResultCard result={result} />
          </li>
        ))}
      </ul>
      {page > 0 && page < totalPages && (
        <button type="button" onClick={handleLoadMore} disabled={loading}>
          Load more
        </button>
      )}
    </section>
  )
}
