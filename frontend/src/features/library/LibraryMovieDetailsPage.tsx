import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { ApiError } from '../../api/apiClient'
import {
  deleteLibraryMovie,
  getLibraryMovie,
  updateLibraryMovie,
  type LibraryMovie,
  type UpdateLibraryMovieInput,
} from '../../api/libraryApi'
import { ConfirmDialog } from '../../shared/ConfirmDialog'
import { FilmIcon, StarIcon } from '../../shared/icons'
import { posterUrl } from '../../shared/posterUrl'
import { ManualFieldsForm } from './ManualFieldsForm'
import { PersonalNoteEditor } from './PersonalNoteEditor'
import { RatingControl } from './RatingControl'
import { StatusControl } from './StatusControl'
import '../../shared/Details.css'

function describeError(err: unknown, fallback: string): string {
  return err instanceof ApiError ? err.detail : fallback
}

export function LibraryMovieDetailsPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [movie, setMovie] = useState<LibraryMovie | null>(null)
  const [loadError, setLoadError] = useState<string | null>(null)
  const [actionError, setActionError] = useState<string | null>(null)
  const [saved, setSaved] = useState(false)
  const [busy, setBusy] = useState(false)
  const [confirmingRemoval, setConfirmingRemoval] = useState(false)

  useEffect(() => {
    if (!id) {
      return
    }

    let ignore = false
    getLibraryMovie(id)
      .then((loaded) => {
        if (!ignore) {
          setMovie(loaded)
        }
      })
      .catch((err: unknown) => {
        if (!ignore) {
          setLoadError(describeError(err, 'Could not load the movie. Try again.'))
        }
      })
    return () => {
      ignore = true
    }
  }, [id])

  async function save(input: UpdateLibraryMovieInput) {
    if (!movie) {
      return
    }

    setBusy(true)
    setActionError(null)
    setSaved(false)
    try {
      setMovie(await updateLibraryMovie(movie.id, input))
      setSaved(true)
    } catch (err) {
      setActionError(describeError(err, 'Could not save your changes. Try again.'))
    } finally {
      setBusy(false)
    }
  }

  async function remove() {
    if (!movie) {
      return
    }

    setBusy(true)
    setActionError(null)
    setSaved(false)
    try {
      await deleteLibraryMovie(movie.id)
      navigate('/library')
    } catch (err) {
      setConfirmingRemoval(false)
      setActionError(describeError(err, 'Could not remove the movie. Try again.'))
      setBusy(false)
    }
  }

  if (loadError) {
    return (
      <section className="page details">
        <h1>Library movie details</h1>
        <p role="alert">{loadError}</p>
      </section>
    )
  }

  if (movie === null) {
    return (
      <section className="page details">
        <h1>Library movie details</h1>
        <p>Loading...</p>
      </section>
    )
  }

  const poster = posterUrl(movie.posterPath)
  const meta = [
    movie.releaseYear !== null ? String(movie.releaseYear) : null,
    movie.runtimeMinutes !== null ? `${movie.runtimeMinutes} min` : null,
    movie.genres !== null && movie.genres.length > 0 ? movie.genres.join(', ') : null,
  ].filter((part): part is string => part !== null)

  return (
    <section className="page details">
      <div className="details__layout">
        {poster ? (
          <img className="details__poster" src={poster} alt={`${movie.title} poster`} />
        ) : (
          <div className="details__placeholder">
            <FilmIcon />
          </div>
        )}

        <div className="details__body">
          <header>
            <h1>{movie.title}</h1>
            {movie.source !== 'manual' && (
              <p className="details__meta" data-testid="movie-meta">
                {meta.join(' · ')}
              </p>
            )}
            {movie.tmdbRating !== null && (
              <p className="details__tmdb" data-testid="tmdb-rating">
                <StarIcon />
                {movie.tmdbRating}
                <span> TMDB</span>
              </p>
            )}
          </header>

          <StatusControl status={movie.status} disabled={busy} onChange={(status) => void save({ status })} />
          <RatingControl
            status={movie.status}
            rating={movie.personalRating}
            disabled={busy}
            onSave={(personalRating) => void save({ personalRating })}
          />
          <PersonalNoteEditor
            key={movie.personalNote ?? ''}
            note={movie.personalNote}
            saving={busy}
            onSave={(personalNote) => void save({ personalNote })}
          />

          {actionError && <p role="alert">{actionError}</p>}
          {saved && <p role="status">Saved.</p>}
        </div>
      </div>

      {movie.source === 'manual' ? (
        <ManualFieldsForm key={movie.id} movie={movie} saving={busy} onSave={(input) => void save(input)} />
      ) : (
        movie.originalTitle || movie.overview ? (
          <div className="details__text">
            {movie.originalTitle && <p>Original title: {movie.originalTitle}</p>}
            {movie.overview && <p>{movie.overview}</p>}
          </div>
        ) : null
      )}

      <button type="button" className="link-danger" disabled={busy} onClick={() => setConfirmingRemoval(true)}>
        Remove from library
      </button>
      {confirmingRemoval && (
        <ConfirmDialog
          title="Remove this movie?"
          message="It is removed from your library only. You can add it again later."
          confirmLabel="Remove"
          disabled={busy}
          onConfirm={() => void remove()}
          onCancel={() => setConfirmingRemoval(false)}
        />
      )}
    </section>
  )
}
