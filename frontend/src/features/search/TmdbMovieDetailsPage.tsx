import { useEffect, useState } from 'react'
import { useParams } from 'react-router-dom'
import { ApiError } from '../../api/apiClient'
import { addTmdbMovie } from '../../api/libraryApi'
import { getMovie, type TmdbMovie } from '../../api/tmdbApi'
import { describeAddError } from '../../shared/addErrorMessage'
import { posterUrl } from '../../shared/posterUrl'

function describeError(err: unknown): string {
  return err instanceof ApiError ? err.detail : 'Something went wrong. Try again.'
}

export function TmdbMovieDetailsPage() {
  const { tmdbId } = useParams()
  const id = Number(tmdbId)
  const [movie, setMovie] = useState<TmdbMovie | null>(null)
  const [loadError, setLoadError] = useState<string | null>(null)
  const [adding, setAdding] = useState(false)
  const [addMessage, setAddMessage] = useState<string | null>(null)

  useEffect(() => {
    let cancelled = false
    getMovie(id)
      .then((data) => {
        if (!cancelled) setMovie(data)
      })
      .catch((err: unknown) => {
        if (!cancelled) setLoadError(describeError(err))
      })
    return () => {
      cancelled = true
    }
  }, [id])

  async function handleAdd() {
    setAdding(true)
    setAddMessage(null)
    try {
      await addTmdbMovie(id)
      setAddMessage('Added to your library.')
    } catch (err) {
      setAddMessage(describeAddError(err, 'Something went wrong. Try again.'))
    } finally {
      setAdding(false)
    }
  }

  const poster = movie ? posterUrl(movie.posterPath) : null

  return (
    <section>
      <h1>Movie details</h1>
      {loadError && <p role="alert">{loadError}</p>}
      {movie && (
        <article>
          {poster ? (
            <img src={poster} alt={`${movie.title} poster`} width={200} />
          ) : (
            <div>No poster available</div>
          )}
          <h2>{movie.title}</h2>
          {movie.releaseYear !== null && <p>Year: {movie.releaseYear}</p>}
          {movie.tmdbRating !== null && <p>Rating: {movie.tmdbRating}</p>}
          {movie.runtimeMinutes !== null && <p>Runtime: {movie.runtimeMinutes} min</p>}
          {movie.genres.length > 0 && <p>{movie.genres.join(', ')}</p>}
          {movie.overview?.trim() && <p>{movie.overview}</p>}
          <button type="button" onClick={() => void handleAdd()} disabled={adding}>
            Add to library
          </button>
          {addMessage && <p role="status">{addMessage}</p>}
        </article>
      )}
    </section>
  )
}
