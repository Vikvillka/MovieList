import { useState } from 'react'
import { ApiError } from '../../api/apiClient'
import { searchMovies, type TmdbSearchResult } from '../../api/tmdbApi'
import { PosterGrid } from '../../shared/cards/PosterGrid'
import { ManualAddForm } from './ManualAddForm'
import { SearchForm } from './SearchForm'
import { SearchResultCard } from './SearchResultCard'
import { CollectionRows } from './CollectionRows'
import './Search.css'

export function SearchPage() {
  const [query, setQuery] = useState<string | null>(null)
  const [results, setResults] = useState<TmdbSearchResult[]>([])
  const [page, setPage] = useState(0)
  const [totalPages, setTotalPages] = useState(0)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [tmdbUnavailable, setTmdbUnavailable] = useState(false)
  const [showManualForm, setShowManualForm] = useState(false)

  async function load(searchQuery: string, pageNumber: number) {
    setLoading(true)
    setError(null)
    setTmdbUnavailable(false)
    try {
      const data = await searchMovies(searchQuery, pageNumber)
      setResults((previous) => (pageNumber === 1 ? data.results : [...previous, ...data.results]))
      setPage(data.page)
      setTotalPages(data.totalPages)
    } catch (err) {
      setError(err instanceof ApiError ? err.detail : 'Search failed. Try again.')
      setTmdbUnavailable(err instanceof ApiError && err.status === 503)
    } finally {
      setLoading(false)
    }
  }

  function handleSearch(nextQuery: string) {
    setQuery(nextQuery)
    void load(nextQuery, 1)
  }

  function handleClear() {
    setQuery(null)
    setResults([])
    setPage(0)
    setTotalPages(0)
    setError(null)
    setTmdbUnavailable(false)
    setShowManualForm(false)
  }

  function handleLoadMore() {
    if (query !== null) {
      void load(query, page + 1)
    }
  }

  const showEmpty = query !== null && !loading && !error && results.length === 0
  const offerManualAdd = query !== null && !loading && (showEmpty || tmdbUnavailable)

  return (
    <section className="page">
      <h1>Search</h1>
      <SearchForm onSearch={handleSearch} onClear={handleClear} disabled={loading} />
      {query === null && <CollectionRows />}
      {loading && <p className="state-message">Searching...</p>}
      {error && <p role="alert">{error}</p>}
      {showEmpty && <p className="state-message">No movies found for &ldquo;{query}&rdquo;.</p>}
      {offerManualAdd && !showManualForm && (
        <button type="button" onClick={() => setShowManualForm(true)}>
          Add manually
        </button>
      )}
      {offerManualAdd && showManualForm && <ManualAddForm />}
      {results.length > 0 && (
        <PosterGrid>
          {results.map((result) => (
            <SearchResultCard key={result.tmdbId} result={result} />
          ))}
        </PosterGrid>
      )}
      {page > 0 && page < totalPages && (
        <button type="button" className="load-more" onClick={handleLoadMore} disabled={loading}>
          Load more
        </button>
      )}
    </section>
  )
}
