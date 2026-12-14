import { useState } from 'react'

interface RatingControlProps {
  status: string
  rating: number | null
  onSave: (rating: number | null) => void
}

const INVALID_RATING_MESSAGE = 'Enter a whole number from 1 to 10.'

export function RatingControl({ status, rating, onSave }: RatingControlProps) {
  const isWatched = status === 'watched'
  const savedText = rating === null ? '' : String(rating)
  // Draft is null until the user types, so the input always shows the saved rating by default.
  const [draft, setDraft] = useState<string | null>(null)
  const [error, setError] = useState<string | null>(null)
  const text = draft ?? savedText

  function handleSave() {
    const trimmed = text.trim()
    const value = Number(trimmed)
    if (!/^\d+$/.test(trimmed) || value < 1 || value > 10) {
      // Dropping the draft restores the saved rating so the rejected entry is not kept.
      setError(INVALID_RATING_MESSAGE)
      setDraft(null)
      return
    }

    setError(null)
    setDraft(null)
    onSave(value)
  }

  function handleClear() {
    setError(null)
    setDraft(null)
    onSave(null)
  }

  return (
    <div>
      <label htmlFor="personal-rating">Personal rating</label>{' '}
      <input
        id="personal-rating"
        type="text"
        inputMode="numeric"
        value={text}
        disabled={!isWatched}
        onChange={(event) => setDraft(event.target.value)}
      />{' '}
      <button type="button" onClick={handleSave} disabled={!isWatched}>
        Save rating
      </button>{' '}
      <button type="button" onClick={handleClear} disabled={!isWatched || rating === null}>
        Clear rating
      </button>
      {!isWatched && <p>Ratings require the Watched status.</p>}
      {error && <p role="alert">{error}</p>}
    </div>
  )
}
