import { useState, type ReactNode } from 'react'
import { Link } from 'react-router-dom'
import { posterUrl } from '../posterUrl'
import { FilmIcon } from '../icons'
import { RatingBadge, StatusBadge } from './StatusBadge'
import './MovieCard.css'

interface MovieCardProps {
  href: string
  title: string
  releaseYear: number | null
  posterPath: string | null
  status?: string
  tmdbRating?: number | null
  personalRating?: number | null
  footer?: ReactNode
}

export function MovieCard({
  href,
  title,
  releaseYear,
  posterPath,
  status,
  tmdbRating = null,
  personalRating = null,
  footer,
}: MovieCardProps) {
  const [failed, setFailed] = useState(false)
  const poster = posterUrl(posterPath)

  return (
    <article className="movie-card">
      <Link to={href} className="movie-card__link">
        <div className="movie-card__poster">
          {poster && !failed ? (
            <img
              src={poster}
              alt={`${title} poster`}
              loading="lazy"
              decoding="async"
              onError={() => setFailed(true)}
            />
          ) : (
            <div className="movie-card__placeholder" data-testid="poster-placeholder">
              <FilmIcon />
            </div>
          )}
          {tmdbRating !== null && <RatingBadge value={tmdbRating} />}
        </div>
        <div className="movie-card__body">
          <h3 className="movie-card__title">{title}</h3>
          <div className="movie-card__meta">
            {releaseYear !== null && <span data-testid="release-year">{releaseYear}</span>}
            {personalRating !== null && (
              <span className="movie-card__personal" data-testid="personal-rating">
                {personalRating}/10
              </span>
            )}
          </div>
          {status && <StatusBadge status={status} />}
        </div>
      </Link>
      {footer && <div className="movie-card__footer">{footer}</div>}
    </article>
  )
}
