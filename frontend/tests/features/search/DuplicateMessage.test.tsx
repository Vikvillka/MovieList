import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError } from '../../../src/api/apiClient'
import { addManualMovie, addTmdbMovie } from '../../../src/api/libraryApi'
import { getMovie } from '../../../src/api/tmdbApi'
import { ManualAddForm } from '../../../src/features/search/ManualAddForm'
import { TmdbMovieDetailsPage } from '../../../src/features/search/TmdbMovieDetailsPage'

vi.mock('../../../src/api/tmdbApi', () => ({ getMovie: vi.fn() }))
vi.mock('../../../src/api/libraryApi', () => ({
  addTmdbMovie: vi.fn(),
  addManualMovie: vi.fn(),
}))

const mockedGetMovie = vi.mocked(getMovie)
const mockedAddTmdbMovie = vi.mocked(addTmdbMovie)
const mockedAddManualMovie = vi.mocked(addManualMovie)

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

const duplicateError = new ApiError(409, 'Movie already in library', 'A movie with the same title and release year is already in your library.')

describe('duplicate add message', () => {
  it('shows the duplicate message on the TMDB details page without a success state', async () => {
    const user = userEvent.setup()
    mockedGetMovie.mockResolvedValue({
      tmdbId: 603,
      title: 'The Matrix',
      originalTitle: null,
      releaseYear: 1999,
      posterPath: null,
      overview: null,
      tmdbRating: null,
      genres: [],
      runtimeMinutes: null,
    })
    mockedAddTmdbMovie.mockRejectedValue(duplicateError)

    render(
      <MemoryRouter initialEntries={['/tmdb/603']}>
        <Routes>
          <Route path="/tmdb/:tmdbId" element={<TmdbMovieDetailsPage />} />
        </Routes>
      </MemoryRouter>,
    )
    await user.click(await screen.findByRole('button', { name: 'Add to library' }))

    expect(await screen.findByRole('status')).toHaveTextContent('This movie is already in your library')
    expect(screen.queryByText('Added to your library.')).not.toBeInTheDocument()
  })

  it('shows the duplicate message in the manual form without a success state', async () => {
    const user = userEvent.setup()
    mockedAddManualMovie.mockRejectedValue(duplicateError)
    render(<ManualAddForm />)

    await user.type(screen.getByLabelText('Title'), 'Dune')
    await user.type(screen.getByLabelText('Release year'), '2021')
    await user.click(screen.getByRole('button', { name: 'Save to library' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('This movie is already in your library')
    expect(screen.queryByText('Added to your library as Want to Watch.')).not.toBeInTheDocument()
  })
})
