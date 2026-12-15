import { useState, type FormEvent } from 'react'
import type { LibraryMovie, UpdateLibraryMovieInput } from '../../api/libraryApi'

const MIN_RELEASE_YEAR = 1880
const MAX_RELEASE_YEAR = 2100

interface ManualFieldsFormProps {
  movie: LibraryMovie
  saving: boolean
  onSave: (input: UpdateLibraryMovieInput) => void
}

export function ManualFieldsForm({ movie, saving, onSave }: ManualFieldsFormProps) {
  const [title, setTitle] = useState(movie.title)
  const [originalTitle, setOriginalTitle] = useState(movie.originalTitle ?? '')
  const [releaseYear, setReleaseYear] = useState(movie.releaseYear === null ? '' : String(movie.releaseYear))
  const [overview, setOverview] = useState(movie.overview ?? '')
  const [genres, setGenres] = useState((movie.genres ?? []).join(', '))
  const [runtime, setRuntime] = useState(movie.runtimeMinutes === null ? '' : String(movie.runtimeMinutes))
  const [error, setError] = useState<string | null>(null)

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const year = Number(releaseYear)
    const minutes = Number(runtime)

    if (title.trim() === '') {
      setError('Enter a title.')
      return
    }
    if (releaseYear.trim() === '' || !Number.isInteger(year) || year < MIN_RELEASE_YEAR || year > MAX_RELEASE_YEAR) {
      setError(`Enter a release year from ${MIN_RELEASE_YEAR} to ${MAX_RELEASE_YEAR}.`)
      return
    }
    if (runtime.trim() !== '' && (!Number.isInteger(minutes) || minutes < 1)) {
      setError('Enter the runtime as a positive whole number of minutes.')
      return
    }

    const genreList = genres
      .split(',')
      .map((genre) => genre.trim())
      .filter((genre) => genre !== '')

    setError(null)
    onSave({
      title: title.trim(),
      originalTitle: originalTitle.trim() === '' ? null : originalTitle.trim(),
      releaseYear: year,
      overview: overview.trim() === '' ? null : overview,
      genres: genreList.length === 0 ? null : genreList,
      runtimeMinutes: runtime.trim() === '' ? null : minutes,
    })
  }

  return (
    <form noValidate onSubmit={handleSubmit}>
      <h3>Movie details</h3>
      <label htmlFor="edit-title">Title</label>{' '}
      <input id="edit-title" type="text" value={title} maxLength={300} onChange={(event) => setTitle(event.target.value)} />
      <br />
      <label htmlFor="edit-original-title">Original title</label>{' '}
      <input
        id="edit-original-title"
        type="text"
        value={originalTitle}
        maxLength={300}
        onChange={(event) => setOriginalTitle(event.target.value)}
      />
      <br />
      <label htmlFor="edit-year">Release year</label>{' '}
      <input id="edit-year" type="number" value={releaseYear} onChange={(event) => setReleaseYear(event.target.value)} />
      <br />
      <label htmlFor="edit-overview">Overview</label>{' '}
      <textarea id="edit-overview" value={overview} rows={3} onChange={(event) => setOverview(event.target.value)} />
      <br />
      <label htmlFor="edit-genres">Genres (comma separated)</label>{' '}
      <input id="edit-genres" type="text" value={genres} onChange={(event) => setGenres(event.target.value)} />
      <br />
      <label htmlFor="edit-runtime">Runtime (minutes)</label>{' '}
      <input id="edit-runtime" type="text" inputMode="numeric" value={runtime} onChange={(event) => setRuntime(event.target.value)} />
      <br />
      <button type="submit" disabled={saving}>
        Save details
      </button>
      {error && <p role="alert">{error}</p>}
    </form>
  )
}
