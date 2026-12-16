import { useEffect, useRef, useState } from 'react'
import { ApiError } from '../../api/apiClient'
import { getCollection, type TmdbSearchResult } from '../../api/tmdbApi'
import { SearchResultCard } from './SearchResultCard'
import './Collections.css'

interface CollectionRowProps {
  collectionKey: string
  title: string
}

type RowState =
  | { status: 'loading' }
  | { status: 'error'; message: string }
  | { status: 'ready'; results: TmdbSearchResult[] }

const MIN_SCROLL_STEP = 240

export function CollectionRow({ collectionKey, title }: CollectionRowProps) {
  const [state, setState] = useState<RowState>({ status: 'loading' })
  const [attempt, setAttempt] = useState(0)
  const trackRef = useRef<HTMLUListElement>(null)

  useEffect(() => {
    let ignore = false
    getCollection(collectionKey)
      .then((results) => {
        if (!ignore) {
          setState({ status: 'ready', results })
        }
      })
      .catch((err: unknown) => {
        if (!ignore) {
          setState({
            status: 'error',
            message: err instanceof ApiError ? err.detail : 'Could not load this row. Try again.',
          })
        }
      })
    return () => {
      ignore = true
    }
  }, [collectionKey, attempt])

  function retry() {
    setState({ status: 'loading' })
    setAttempt((value) => value + 1)
  }

  function scroll(direction: 1 | -1) {
    const track = trackRef.current
    if (track) {
      const step = Math.max(track.clientWidth * 0.8, MIN_SCROLL_STEP)
      track.scrollBy({ left: direction * step, behavior: 'smooth' })
    }
  }

  return (
    <section className="collection-row" aria-label={title}>
      <div className="collection-row__header">
        <h2>{title}</h2>
        {state.status === 'ready' && state.results.length > 0 && (
          <div className="collection-row__arrows">
            <button type="button" aria-label="Scroll left" onClick={() => scroll(-1)}>
              &lsaquo;
            </button>
            <button type="button" aria-label="Scroll right" onClick={() => scroll(1)}>
              &rsaquo;
            </button>
          </div>
        )}
      </div>

      {state.status === 'loading' && <p className="state-message">Loading...</p>}
      {state.status === 'error' && (
        <div className="state-message">
          <p role="alert">{state.message}</p>
          <button type="button" onClick={retry}>
            Try again
          </button>
        </div>
      )}
      {state.status === 'ready' && state.results.length === 0 && (
        <p className="state-message">No movies to show.</p>
      )}
      {state.status === 'ready' && state.results.length > 0 && (
        <ul className="collection-row__track" ref={trackRef}>
          {state.results.map((result) => (
            <li key={result.tmdbId}>
              <SearchResultCard result={result} />
            </li>
          ))}
        </ul>
      )}
    </section>
  )
}
