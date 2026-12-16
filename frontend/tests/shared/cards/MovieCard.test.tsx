import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, describe, expect, it } from 'vitest'
import { MovieCard } from '../../../src/shared/cards/MovieCard'

afterEach(() => {
  cleanup()
})

function renderCard(props: Partial<React.ComponentProps<typeof MovieCard>> = {}) {
  return render(
    <MemoryRouter>
      <MovieCard
        href="/library/1"
        title="Dune"
        releaseYear={2021}
        posterPath="/dune.jpg"
        tmdbRating={8.0}
        {...props}
      />
    </MemoryRouter>,
  )
}

describe('MovieCard', () => {
  it('renders poster, title, year, and links to the details route', () => {
    renderCard()

    expect(screen.getByRole('img', { name: 'Dune poster' })).toHaveAttribute(
      'src',
      expect.stringContaining('/dune.jpg'),
    )
    expect(screen.getByText('Dune')).toBeInTheDocument()
    expect(screen.getByText('2021')).toBeInTheDocument()
    expect(screen.getByRole('link')).toHaveAttribute('href', '/library/1')
  })

  it('shows a placeholder when the poster path is null', () => {
    renderCard({ posterPath: null })

    expect(screen.queryByRole('img')).not.toBeInTheDocument()
    expect(screen.getByTestId('poster-placeholder')).toBeInTheDocument()
  })

  it('shows the placeholder after the image fails to load', () => {
    renderCard()

    fireEvent.error(screen.getByRole('img', { name: 'Dune poster' }))

    expect(screen.queryByRole('img')).not.toBeInTheDocument()
    expect(screen.getByTestId('poster-placeholder')).toBeInTheDocument()
  })

  it('omits the year, TMDB rating, and personal rating when null', () => {
    renderCard({ releaseYear: null, tmdbRating: null, personalRating: null })

    expect(screen.queryByTestId('release-year')).not.toBeInTheDocument()
    expect(screen.queryByTestId('tmdb-rating')).not.toBeInTheDocument()
    expect(screen.queryByTestId('personal-rating')).not.toBeInTheDocument()
  })

  it('shows the TMDB rating and the personal rating separately', () => {
    renderCard({ tmdbRating: 7.9, personalRating: 9 })

    expect(screen.getByTestId('tmdb-rating')).toHaveTextContent('7.9')
    expect(screen.getByTestId('personal-rating')).toHaveTextContent('9/10')
  })

  it('shows a status badge only when a status is given', () => {
    const { rerender } = renderCard()
    expect(screen.queryByTestId('status-badge')).not.toBeInTheDocument()

    rerender(
      <MemoryRouter>
        <MovieCard href="/library/1" title="Dune" releaseYear={2021} posterPath={null} status="watched" />
      </MemoryRouter>,
    )
    expect(screen.getByTestId('status-badge')).toHaveTextContent('Watched')
  })

  it('renders the footer outside the link', () => {
    renderCard({ footer: <button type="button">Add to Library</button> })

    const button = screen.getByRole('button', { name: 'Add to Library' })
    expect(screen.getByRole('link')).not.toContainElement(button)
  })
})
