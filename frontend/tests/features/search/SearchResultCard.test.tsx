import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError } from '../../../src/api/apiClient'
import { addTmdbMovie } from '../../../src/api/libraryApi'
import type { TmdbSearchResult } from '../../../src/api/tmdbApi'
import { SearchResultCard } from '../../../src/features/search/SearchResultCard'

vi.mock('../../../src/api/libraryApi', () => ({ addTmdbMovie: vi.fn() }))

const mockedAddTmdbMovie = vi.mocked(addTmdbMovie)

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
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

    expect(screen.getByTestId('poster-placeholder')).toBeInTheDocument()
    expect(screen.queryByRole('img')).not.toBeInTheDocument()
  })

  it('shows the poster image when posterPath is present', () => {
    renderCard(movie)

    expect(screen.getByRole('img', { name: 'The Matrix poster' })).toHaveAttribute(
      'src',
      expect.stringContaining('/matrix.jpg'),
    )
  })

  it('links the card to the TMDB details route', () => {
    renderCard(movie)

    expect(screen.getByRole('link')).toHaveAttribute('href', '/tmdb/603')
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

  it('omits the rating when it is missing', () => {
    renderCard({ ...movie, tmdbRating: null })

    expect(screen.queryByTestId('tmdb-rating')).not.toBeInTheDocument()
  })

  it('shows the rating when it is present', () => {
    renderCard(movie)

    expect(screen.getByTestId('tmdb-rating')).toHaveTextContent('8.2')
  })

  it('offers Add to Library outside the card link for movies not in the library', () => {
    renderCard(movie)

    const button = screen.getByRole('button', { name: 'Add to Library' })
    expect(screen.getByRole('link')).not.toContainElement(button)
    expect(screen.queryByText('In Library')).not.toBeInTheDocument()
  })

  it('shows In Library and no add button for movies already in the library', () => {
    renderCard({ ...movie, inLibrary: true })

    expect(screen.getByText('In Library')).toBeInTheDocument()
    expect(screen.queryByRole('button', { name: 'Add to Library' })).not.toBeInTheDocument()
  })

  it('adds the movie and shows In Library with success feedback', async () => {
    const user = userEvent.setup()
    mockedAddTmdbMovie.mockResolvedValue({} as never)
    renderCard(movie)

    await user.click(screen.getByRole('button', { name: 'Add to Library' }))

    expect(mockedAddTmdbMovie).toHaveBeenCalledWith(603)
    expect(await screen.findByText('In Library')).toBeInTheDocument()
    expect(screen.getByRole('status')).toHaveTextContent('Added to your library.')
    expect(screen.queryByRole('button', { name: 'Add to Library' })).not.toBeInTheDocument()
  })

  it('shows In Library with the duplicate message on a 409', async () => {
    const user = userEvent.setup()
    mockedAddTmdbMovie.mockRejectedValue(new ApiError(409, 'Conflict', 'Already added.'))
    renderCard(movie)

    await user.click(screen.getByRole('button', { name: 'Add to Library' }))

    expect(await screen.findByText('In Library')).toBeInTheDocument()
    expect(screen.getByRole('status')).toHaveTextContent('This movie is already in your library')
  })

  it('shows an error and keeps the button when the add fails', async () => {
    const user = userEvent.setup()
    mockedAddTmdbMovie.mockRejectedValue(new ApiError(503, 'Unavailable', 'TMDB is unavailable.'))
    renderCard(movie)

    await user.click(screen.getByRole('button', { name: 'Add to Library' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('TMDB is unavailable.')
    expect(screen.queryByText('In Library')).not.toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Add to Library' })).toBeEnabled()
  })
})
