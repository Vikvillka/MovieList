import { Link } from 'react-router-dom'
import type { TmdbSearchResult } from '../../api/tmdbApi'
import { posterUrl } from '../../shared/posterUrl'

interface SearchResultCardProps {
  result: TmdbSearchResult
}

export function SearchResultCard({ result }: SearchResultCardProps) {
  const poster = posterUrl(result.posterPath)
  const overview = result.overview?.trim() ? result.overview : null

  return (
    <article>
      {poster ? (
        <img src={poster} alt={`${result.title} poster`} width={120} />
      ) : (
        <div>No poster available</div>
      )}
      <h2>
        <Link to={`/tmdb/${result.tmdbId}`}>{result.title}</Link>
      </h2>
      {result.inLibrary && <p>In library</p>}
      {result.releaseYear !== null && <p data-testid="release-year">{result.releaseYear}</p>}
      {result.tmdbRating !== null && <p data-testid="rating">Rating: {result.tmdbRating}</p>}
      {overview && <p data-testid="overview">{overview}</p>}
    </article>
  )
}
