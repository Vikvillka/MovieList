import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError } from '../../../src/api/apiClient'
import { addTmdbMovie } from '../../../src/api/libraryApi'
import { getMovie } from '../../../src/api/tmdbApi'
import { TmdbMovieDetailsPage } from '../../../src/features/search/TmdbMovieDetailsPage'

vi.mock('../../../src/api/tmdbApi', () => ({ getMovie: vi.fn() }))
vi.mock('../../../src/api/libraryApi', () => ({ addTmdbMovie: vi.fn() }))

const mockedGetMovie = vi.mocked(getMovie)
const mockedAddTmdbMovie = vi.mocked(addTmdbMovie)

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

function renderDetails() {
  return render(
    <MemoryRouter initialEntries={['/tmdb/603']}>
      <Routes>
        <Route path="/tmdb/:tmdbId" element={<TmdbMovieDetailsPage />} />
      </Routes>
    </MemoryRouter>,
  )
}

describe('TmdbMovieDetailsPage', () => {
  it('shows TMDB details for the requested movie', async () => {
    mockedGetMovie.mockResolvedValue({
      tmdbId: 603,
      title: 'The Matrix',
      originalTitle: 'The Matrix',
      releaseYear: 1999,
      posterPath: null,
      overview: 'A hacker learns the truth.',
      tmdbRating: 8.2,
      genres: ['Action', 'Science Fiction'],
      runtimeMinutes: 136,
    })
    renderDetails()

    expect(await screen.findByRole('heading', { name: 'The Matrix' })).toBeInTheDocument()
    expect(mockedGetMovie).toHaveBeenCalledWith(603)
    expect(screen.getByText('Action, Science Fiction')).toBeInTheDocument()
  })

  it('adds the movie to the library when "Add to library" is clicked', async () => {
    const user = userEvent.setup()
    mockedGetMovie.mockResolvedValue({
      tmdbId: 603,
      title: 'The Matrix',
      originalTitle: null,
      releaseYear: null,
      posterPath: null,
      overview: null,
      tmdbRating: null,
      genres: [],
      runtimeMinutes: null,
    })
    mockedAddTmdbMovie.mockResolvedValue({} as never)
    renderDetails()

    await user.click(await screen.findByRole('button', { name: 'Add to library' }))

    expect(mockedAddTmdbMovie).toHaveBeenCalledWith(603)
    expect(await screen.findByText('Added to your library.')).toBeInTheDocument()
  })

  it('shows an understandable message when TMDB is unavailable', async () => {
    mockedGetMovie.mockRejectedValue(
      new ApiError(503, 'TMDB unavailable', 'TMDB cannot be reached right now. Try again later.'),
    )
    renderDetails()

    expect(
      await screen.findByText('TMDB cannot be reached right now. Try again later.'),
    ).toBeInTheDocument()
  })
})
