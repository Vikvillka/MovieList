interface RatingControlProps {
  status: string
  rating: number | null
  onSave: (rating: number | null) => void
  disabled?: boolean
}

const RATINGS = Array.from({ length: 10 }, (_, index) => index + 1)

export function RatingControl({ status, rating, onSave, disabled = false }: RatingControlProps) {
  if (status !== 'watched') {
    return <p className="rating-hint">Ratings require the Watched status.</p>
  }

  return (
    <div className="rating-picker" role="group" aria-label="Personal rating">
      {RATINGS.map((value) => (
        <button
          key={value}
          type="button"
          className={value === rating ? 'rating-picker__item rating-picker__item--active' : 'rating-picker__item'}
          aria-pressed={value === rating}
          disabled={disabled}
          // Selecting the current rating again clears it.
          onClick={() => onSave(value === rating ? null : value)}
        >
          {value}
        </button>
      ))}
    </div>
  )
}
