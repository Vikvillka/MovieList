import { StarIcon } from '../icons'

interface StatusBadgeProps {
  status: string
}

const STATUS_LABELS: Record<string, string> = {
  want_to_watch: 'Want to Watch',
  watched: 'Watched',
}

export function StatusBadge({ status }: StatusBadgeProps) {
  return (
    <span className={`status-badge status-badge--${status}`} data-testid="status-badge">
      {STATUS_LABELS[status] ?? status}
    </span>
  )
}

export function RatingBadge({ value }: { value: number }) {
  return (
    <span className="rating-badge" data-testid="tmdb-rating">
      <StarIcon />
      {value}
    </span>
  )
}
