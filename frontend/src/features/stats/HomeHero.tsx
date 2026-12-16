import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { listLibraryMovies } from '../../api/libraryApi'
import { posterUrl } from '../../shared/posterUrl'
import './Home.css'

const MAX_COLLAGE_POSTERS = 8

export function HomeHero() {
  const [posters, setPosters] = useState<string[]>([])

  useEffect(() => {
    let ignore = false
    listLibraryMovies({ status: 'all', q: '', sort: 'added_desc' })
      .then((movies) => {
        if (!ignore) {
          const urls = movies
            .map((movie) => posterUrl(movie.posterPath))
            .filter((url): url is string => url !== null)
          setPosters(urls.slice(0, MAX_COLLAGE_POSTERS))
        }
      })
      .catch(() => {
        // The hero is decorative; the gradient fallback is used instead.
      })
    return () => {
      ignore = true
    }
  }, [])

  return (
    <header className="hero">
      {posters.length > 0 ? (
        <div className="hero__collage" aria-hidden="true">
          {posters.map((url, index) => (
            <img key={index} src={url} alt="" data-testid="hero-poster" loading="lazy" />
          ))}
        </div>
      ) : (
        <div className="hero__fallback" data-testid="hero-fallback" aria-hidden="true" />
      )}
      <div className="hero__content">
        <h1>My Movie Collection</h1>
        <p>Track, discover and enjoy your favorite movies</p>
        <Link to="/search" className="button-link">
          Discover Movies
        </Link>
      </div>
    </header>
  )
}
