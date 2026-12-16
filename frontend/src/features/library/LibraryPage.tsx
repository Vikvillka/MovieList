import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { getLibraryStatistics } from '../../api/libraryApi'
import { CollectionBrowser } from './CollectionBrowser'
import './Library.css'

export function LibraryPage() {
  const [total, setTotal] = useState<number | null>(null)

  useEffect(() => {
    let ignore = false
    getLibraryStatistics()
      .then((stats) => {
        if (!ignore) {
          setTotal(stats.total)
        }
      })
      .catch(() => {
        // The count is optional; the list reports its own errors.
      })
    return () => {
      ignore = true
    }
  }, [])

  return (
    <section className="page">
      <header className="page-header">
        <div>
          <h1>My Library</h1>
          <p className="page-subtitle">Your personal movie collection</p>
          {total !== null && <p className="page-count">{total === 1 ? '1 movie' : `${total} movies`}</p>}
        </div>
        <Link to="/search" className="button-link">
          Add Movie
        </Link>
      </header>
      <CollectionBrowser
        emptyAction={
          <Link to="/search" className="button-link">
            Find movies to add
          </Link>
        }
      />
    </section>
  )
}
