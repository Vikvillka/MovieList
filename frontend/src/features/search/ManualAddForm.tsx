import { useState, type FormEvent } from 'react'
import { addManualMovie } from '../../api/libraryApi'
import { describeAddError } from '../../shared/addErrorMessage'

const MIN_RELEASE_YEAR = 1880
const MAX_RELEASE_YEAR = 2100

export function ManualAddForm() {
  const [title, setTitle] = useState('')
  const [releaseYear, setReleaseYear] = useState('')
  const [validationError, setValidationError] = useState<string | null>(null)
  const [serverError, setServerError] = useState<string | null>(null)
  const [saved, setSaved] = useState(false)
  const [saving, setSaving] = useState(false)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const trimmedTitle = title.trim()
    const year = Number(releaseYear)

    if (trimmedTitle === '') {
      setValidationError('Enter a title.')
      return
    }
    if (releaseYear.trim() === '' || !Number.isInteger(year) || year < MIN_RELEASE_YEAR || year > MAX_RELEASE_YEAR) {
      setValidationError(`Enter a release year from ${MIN_RELEASE_YEAR} to ${MAX_RELEASE_YEAR}.`)
      return
    }

    setValidationError(null)
    setServerError(null)
    setSaved(false)
    setSaving(true)
    try {
      await addManualMovie({ title: trimmedTitle, releaseYear: year })
      setSaved(true)
    } catch (err) {
      setServerError(describeAddError(err, 'Could not save the movie. Try again.'))
    } finally {
      setSaving(false)
    }
  }

  return (
    <form noValidate onSubmit={handleSubmit}>
      <h2>Add manually</h2>
      <label htmlFor="manual-title">Title</label>{' '}
      <input id="manual-title" type="text" value={title} maxLength={300} onChange={(event) => setTitle(event.target.value)} />
      <br />
      <label htmlFor="manual-year">Release year</label>{' '}
      <input
        id="manual-year"
        type="number"
        value={releaseYear}
        min={MIN_RELEASE_YEAR}
        max={MAX_RELEASE_YEAR}
        onChange={(event) => setReleaseYear(event.target.value)}
      />
      <br />
      <button type="submit" disabled={saving}>
        Save to library
      </button>
      {validationError && <p role="alert">{validationError}</p>}
      {serverError && <p role="alert">{serverError}</p>}
      {saved && <p role="status">Added to your library as Want to Watch.</p>}
    </form>
  )
}
