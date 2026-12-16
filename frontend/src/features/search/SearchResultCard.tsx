import { useState } from 'react'
import { ApiError } from '../../api/apiClient'
import { addTmdbMovie } from '../../api/libraryApi'
import type { TmdbSearchResult } from '../../api/tmdbApi'
import { MovieCard } from '../../shared/cards/MovieCard'
import { ALREADY_IN_LIBRARY_MESSAGE, describeAddError } from '../../shared/addErrorMessage'

interface SearchResultCardProps {
  result: TmdbSearchResult
}

export function SearchResultCard({ result }: SearchResultCardProps) {
  const [added, setAdded] = useState(false)
  const [adding, setAdding] = useState(false)
  const [message, setMessage] = useState<{ kind: 'status' | 'alert'; text: string } | null>(null)
  const overview = result.overview?.trim() ? result.overview : null
  const inLibrary = result.inLibrary || added

  async function handleAdd() {
    setAdding(true)
    setMessage(null)
    try {
      await addTmdbMovie(result.tmdbId)
      setAdded(true)
      setMessage({ kind: 'status', text: 'Added to your library.' })
    } catch (err) {
      if (err instanceof ApiError && err.status === 409) {
        setAdded(true)
        setMessage({ kind: 'status', text: ALREADY_IN_LIBRARY_MESSAGE })
      } else {
        setMessage({ kind: 'alert', text: describeAddError(err, 'Could not add the movie. Try again.') })
      }
    } finally {
      setAdding(false)
    }
  }

  return (
    <MovieCard
      href={`/tmdb/${result.tmdbId}`}
      title={result.title}
      releaseYear={result.releaseYear}
      posterPath={result.posterPath}
      tmdbRating={result.tmdbRating}
      footer={
        <div className="search-card__footer">
          {overview && (
            <p className="search-card__overview" data-testid="overview">
              {overview}
            </p>
          )}
          {inLibrary ? (
            <span className="search-card__in-library">In Library</span>
          ) : (
            <button type="button" onClick={() => void handleAdd()} disabled={adding}>
              Add to Library
            </button>
          )}
          {message && <p role={message.kind}>{message.text}</p>}
        </div>
      }
    />
  )
}
