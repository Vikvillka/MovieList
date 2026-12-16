import { useEffect, useState } from 'react'
import { getLibraryStatistics, type LibraryStatistics } from '../../api/libraryApi'
import { FilmIcon, StarIcon } from '../../shared/icons'
import './Home.css'

export function StatsPanel() {
  const [stats, setStats] = useState<LibraryStatistics | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let ignore = false
    getLibraryStatistics()
      .then((result) => {
        if (!ignore) {
          setStats(result)
        }
      })
      .catch(() => {
        if (!ignore) {
          setError('Could not load statistics. Try again.')
        }
      })
    return () => {
      ignore = true
    }
  }, [])

  if (error) {
    return <p role="alert">{error}</p>
  }

  if (stats === null) {
    return <p>Loading...</p>
  }

  return (
    <section aria-label="Library statistics">
      {stats.total === 0 && (
        <p className="state-message">Your library is empty. Add your first movie to see statistics.</p>
      )}
      <dl className="stats">
        <div className="stat-tile">
          <FilmIcon />
          <dt>Total Movies</dt>
          <dd data-testid="stat-total">{stats.total}</dd>
        </div>
        <div className="stat-tile">
          <dt>Want to Watch</dt>
          <dd data-testid="stat-want-to-watch">{stats.wantToWatch}</dd>
        </div>
        <div className="stat-tile">
          <dt>Watched</dt>
          <dd data-testid="stat-watched">{stats.watched}</dd>
        </div>
        <div className="stat-tile">
          <StarIcon />
          <dt>Average Rating</dt>
          <dd data-testid="stat-average">
            {stats.averagePersonalRating === null ? 'Not available' : stats.averagePersonalRating}
          </dd>
        </div>
      </dl>
    </section>
  )
}
