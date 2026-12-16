import { useState, type ReactNode } from 'react'
import { PosterGrid } from '../../shared/cards/PosterGrid'
import { MovieCard } from '../../shared/cards/MovieCard'
import { useDebouncedValue } from '../../shared/useDebouncedValue'
import { LibraryFilters } from './LibraryFilters'
import { useLibraryList } from './useLibraryList'
import './Library.css'

const SEARCH_DEBOUNCE_MS = 300

interface CollectionBrowserProps {
  defaultSort?: string
  emptyAction?: ReactNode
}

export function CollectionBrowser({ defaultSort = 'added_desc', emptyAction }: CollectionBrowserProps) {
  const [search, setSearch] = useState('')
  const debouncedSearch = useDebouncedValue(search, SEARCH_DEBOUNCE_MS)
  const [status, setStatus] = useState('all')
  const [sort, setSort] = useState(defaultSort)
  const { movies, loading, error } = useLibraryList({ status, q: debouncedSearch, sort })

  const isFiltered = status !== 'all' || debouncedSearch !== ''

  return (
    <div className="collection-browser">
      <LibraryFilters
        search={search}
        status={status}
        sort={sort}
        onSearchChange={setSearch}
        onStatusChange={setStatus}
        onSortChange={setSort}
      />
      {error && <p role="alert">{error}</p>}
      {!error && loading && <p className="state-message">Loading...</p>}
      {!error && !loading && movies.length === 0 && isFiltered && (
        <p className="state-message">No movies match your search or filters.</p>
      )}
      {!error && !loading && movies.length === 0 && !isFiltered && (
        <div className="state-message">
          <p>Your library is empty.</p>
          {emptyAction}
        </div>
      )}
      {!error && !loading && movies.length > 0 && (
        <PosterGrid>
          {movies.map((movie) => (
            <MovieCard
              key={movie.id}
              href={`/library/${movie.id}`}
              title={movie.title}
              releaseYear={movie.releaseYear}
              posterPath={movie.posterPath}
              status={movie.status}
              tmdbRating={movie.tmdbRating}
              personalRating={movie.personalRating}
            />
          ))}
        </PosterGrid>
      )}
    </div>
  )
}
