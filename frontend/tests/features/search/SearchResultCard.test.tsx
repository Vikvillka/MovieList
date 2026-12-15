import { cleanup, render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, describe, expect, it } from 'vitest'
import type { TmdbSearchResult } from '../../../src/api/tmdbApi'
import { SearchResultCard } from '../../../src/features/search/SearchResultCard'

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
})

const movie: TmdbSearchResult = {
  tmdbId: 603,
  title: 'The Matrix',
  originalTitle: 'The Matrix',
  releaseYear: 1999,
  posterPath: '/matrix.jpg',
  overview: 'A hacker learns the truth.',
  tmdbRating: 8.2,
  inLibrary: false,
}

function renderCard(result: TmdbSearchResult) {
  return render(
    <MemoryRouter>
      <SearchResultCard result={result} />
    </MemoryRouter>,
  )
}

describe('SearchResultCard', () => {
  it('shows a placeholder instead of a poster when posterPath is missing', () => {
    renderCard({ ...movie, posterPath: null })

    expect(screen.getByText('No poster available')).toBeInTheDocument()
    expect(screen.queryByRole('img')).not.toBeInTheDocument()
  })

  it('shows the poster image when posterPath is present', () => {
    renderCard(movie)

    expect(screen.getByRole('img', { name: 'The Matrix poster' })).toHaveAttribute(
      'src',
      expect.stringContaining('/matrix.jpg'),
    )
  })

  it('omits the overview block when the overview is blank', () => {
    renderCard({ ...movie, overview: '   ' })

    expect(screen.queryByTestId('overview')).not.toBeInTheDocument()
  })

  it('shows the overview when it is present', () => {
    renderCard(movie)

    expect(screen.getByTestId('overview')).toHaveTextContent('A hacker learns the truth.')
  })

  it('omits the release year when it is missing', () => {
    renderCard({ ...movie, releaseYear: null })

    expect(screen.queryByTestId('release-year')).not.toBeInTheDocument()
  })

  it('shows the release year when it is present', () => {
    renderCard(movie)

    expect(screen.getByTestId('release-year')).toHaveTextContent('1999')
  })

  it('shows the In library badge only for movies already in the library', () => {
    const { unmount } = renderCard(movie)
    expect(screen.queryByText('In library')).not.toBeInTheDocument()
    unmount()

    renderCard({ ...movie, inLibrary: true })
    expect(screen.getByText('In library')).toBeInTheDocument()
  })

  it('omits the rating when it is missing', () => {
    renderCard({ ...movie, tmdbRating: null })

    expect(screen.queryByTestId('rating')).not.toBeInTheDocument()
  })

  it('shows the rating when it is present', () => {
    renderCard(movie)

    expect(screen.getByTestId('rating')).toHaveTextContent('8.2')
  })
})
