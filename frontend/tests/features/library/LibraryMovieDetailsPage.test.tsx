import { cleanup, render, screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError } from '../../../src/api/apiClient'
import {
  deleteLibraryMovie,
  getLibraryMovie,
  updateLibraryMovie,
  type LibraryMovie,
} from '../../../src/api/libraryApi'
import { LibraryMovieDetailsPage } from '../../../src/features/library/LibraryMovieDetailsPage'

vi.mock('../../../src/api/libraryApi', () => ({
  getLibraryMovie: vi.fn(),
  updateLibraryMovie: vi.fn(),
  deleteLibraryMovie: vi.fn(),
}))

const mockedGet = vi.mocked(getLibraryMovie)
const mockedUpdate = vi.mocked(updateLibraryMovie)
const mockedDelete = vi.mocked(deleteLibraryMovie)

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

const tmdbMovie: LibraryMovie = {
  id: 'm1',
  source: 'tmdb',
  tmdbId: 603,
  title: 'The Matrix',
  originalTitle: null,
  releaseYear: 1999,
  posterPath: null,
  overview: 'A hacker learns the truth.',
  genres: ['Sci-Fi'],
  runtimeMinutes: 136,
  tmdbRating: 8.2,
  status: 'want_to_watch',
  personalRating: null,
  personalNote: null,
  dateAdded: '2026-12-01T10:00:00Z',
}

const manualMovie: LibraryMovie = {
  ...tmdbMovie,
  id: 'm2',
  source: 'manual',
  tmdbId: null,
  title: 'Home Video',
  releaseYear: 2005,
  overview: null,
  genres: [],
  runtimeMinutes: null,
  tmdbRating: null,
}

function renderPage(movie: LibraryMovie) {
  mockedGet.mockResolvedValue(movie)
  return render(
    <MemoryRouter initialEntries={[`/library/${movie.id}`]}>
      <Routes>
        <Route path="/library/:id" element={<LibraryMovieDetailsPage />} />
        <Route path="/library" element={<h1>Library list</h1>} />
      </Routes>
    </MemoryRouter>,
  )
}

describe('LibraryMovieDetailsPage', () => {
  it('saves a note and displays it with a success message', async () => {
    const user = userEvent.setup()
    renderPage(tmdbMovie)
    mockedUpdate.mockResolvedValue({ ...tmdbMovie, personalNote: 'Great ending' })

    await user.type(await screen.findByRole('textbox', { name: 'Personal note' }), 'Great ending')
    await user.click(screen.getByRole('button', { name: 'Save note' }))

    expect(mockedUpdate).toHaveBeenCalledWith('m1', { personalNote: 'Great ending' })
    expect(await screen.findByRole('status')).toHaveTextContent('Saved.')
    expect(screen.getByRole('textbox', { name: 'Personal note' })).toHaveValue('Great ending')
  })

  it('shows the title as the heading with year, runtime, genres, and the TMDB rating', async () => {
    renderPage(tmdbMovie)

    expect(await screen.findByRole('heading', { name: 'The Matrix' })).toBeInTheDocument()
    expect(screen.getByTestId('movie-meta')).toHaveTextContent('1999')
    expect(screen.getByTestId('movie-meta')).toHaveTextContent('136 min')
    expect(screen.getByTestId('movie-meta')).toHaveTextContent('Sci-Fi')
    expect(screen.getByTestId('tmdb-rating')).toHaveTextContent('8.2')
  })

  it('saves a status change immediately', async () => {
    const user = userEvent.setup()
    renderPage(tmdbMovie)
    mockedUpdate.mockResolvedValue({ ...tmdbMovie, status: 'watched' })

    await user.click(await screen.findByRole('button', { name: 'Watched' }))

    expect(mockedUpdate).toHaveBeenCalledWith('m1', { status: 'watched' })
    expect(await screen.findByRole('button', { name: 'Watched' })).toHaveAttribute('aria-pressed', 'true')
  })

  it('saves a rating with one click for a Watched movie', async () => {
    const user = userEvent.setup()
    renderPage({ ...tmdbMovie, status: 'watched' })
    mockedUpdate.mockResolvedValue({ ...tmdbMovie, status: 'watched', personalRating: 9 })

    await user.click(await screen.findByRole('button', { name: '9' }))

    expect(mockedUpdate).toHaveBeenCalledWith('m1', { personalRating: 9 })
    expect(await screen.findByRole('button', { name: '9' })).toHaveAttribute('aria-pressed', 'true')
  })

  it('keeps the previous status and shows an error when a status change fails', async () => {
    const user = userEvent.setup()
    renderPage(tmdbMovie)
    mockedUpdate.mockRejectedValue(new ApiError(500, 'Server error', 'The request failed.'))

    await user.click(await screen.findByRole('button', { name: 'Watched' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('The request failed.')
    expect(screen.getByRole('button', { name: 'Want to Watch' })).toHaveAttribute('aria-pressed', 'true')
    expect(screen.queryByRole('status')).not.toBeInTheDocument()
  })

  it('shows TMDB data as read-only text for a TMDB movie', async () => {
    renderPage(tmdbMovie)

    expect(await screen.findByText('A hacker learns the truth.')).toBeInTheDocument()
    expect(screen.getByText('The Matrix')).toBeInTheDocument()
    expect(screen.queryByRole('textbox', { name: 'Title' })).not.toBeInTheDocument()
    expect(screen.queryByRole('button', { name: 'Save details' })).not.toBeInTheDocument()
  })

  it('lets the user edit the fields of a manual movie', async () => {
    const user = userEvent.setup()
    renderPage(manualMovie)
    mockedUpdate.mockResolvedValue({ ...manualMovie, title: 'Home Video 2' })

    const title = await screen.findByRole('textbox', { name: 'Title' })
    await user.clear(title)
    await user.type(title, 'Home Video 2')
    await user.type(screen.getByRole('textbox', { name: 'Genres (comma separated)' }), 'Drama, Family')
    await user.type(screen.getByRole('textbox', { name: 'Runtime (minutes)' }), '90')
    await user.click(screen.getByRole('button', { name: 'Save details' }))

    expect(mockedUpdate).toHaveBeenCalledWith('m2', {
      title: 'Home Video 2',
      originalTitle: null,
      releaseYear: 2005,
      overview: null,
      genres: ['Drama', 'Family'],
      runtimeMinutes: 90,
    })
    expect(await screen.findByRole('status')).toHaveTextContent('Saved.')
  })

  it('does not send a manual movie with an empty title', async () => {
    const user = userEvent.setup()
    renderPage(manualMovie)

    await user.clear(await screen.findByRole('textbox', { name: 'Title' }))
    await user.click(screen.getByRole('button', { name: 'Save details' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Enter a title.')
    expect(mockedUpdate).not.toHaveBeenCalled()
  })

  it('asks for confirmation before removing and deletes only after confirming', async () => {
    const user = userEvent.setup()
    renderPage(tmdbMovie)
    mockedDelete.mockResolvedValue(undefined)

    await user.click(await screen.findByRole('button', { name: 'Remove from library' }))
    expect(mockedDelete).not.toHaveBeenCalled()

    const dialog = screen.getByRole('alertdialog')
    await user.click(within(dialog).getByRole('button', { name: 'Remove' }))

    expect(mockedDelete).toHaveBeenCalledWith('m1')
    expect(await screen.findByRole('heading', { name: 'Library list' })).toBeInTheDocument()
  })

  it('leaves the movie unchanged when the removal is cancelled', async () => {
    const user = userEvent.setup()
    renderPage(tmdbMovie)

    await user.click(await screen.findByRole('button', { name: 'Remove from library' }))
    await user.click(within(screen.getByRole('alertdialog')).getByRole('button', { name: 'Cancel' }))

    expect(screen.queryByRole('alertdialog')).not.toBeInTheDocument()
    expect(mockedDelete).not.toHaveBeenCalled()
    expect(screen.getByText('The Matrix')).toBeInTheDocument()
  })

  it('shows an error and no success state when saving fails', async () => {
    const user = userEvent.setup()
    renderPage(tmdbMovie)
    mockedUpdate.mockRejectedValue(new ApiError(500, 'Server error', 'The request failed.'))

    await user.type(await screen.findByRole('textbox', { name: 'Personal note' }), 'Note')
    await user.click(screen.getByRole('button', { name: 'Save note' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('The request failed.')
    expect(screen.queryByRole('status')).not.toBeInTheDocument()
  })

  it('shows an error and keeps the movie when removal fails', async () => {
    const user = userEvent.setup()
    renderPage(tmdbMovie)
    mockedDelete.mockRejectedValue(new ApiError(500, 'Server error', 'The request failed.'))

    await user.click(await screen.findByRole('button', { name: 'Remove from library' }))
    await user.click(within(screen.getByRole('alertdialog')).getByRole('button', { name: 'Remove' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('The request failed.')
    expect(screen.getByText('The Matrix')).toBeInTheDocument()
    expect(screen.queryByRole('heading', { name: 'Library list' })).not.toBeInTheDocument()
  })

  it('shows an error when the movie cannot be loaded', async () => {
    mockedGet.mockRejectedValue(new ApiError(404, 'Movie not found', 'No library movie with id m9.'))

    render(
      <MemoryRouter initialEntries={['/library/m9']}>
        <Routes>
          <Route path="/library/:id" element={<LibraryMovieDetailsPage />} />
        </Routes>
      </MemoryRouter>,
    )

    expect(await screen.findByRole('alert')).toHaveTextContent('No library movie with id m9.')
  })
})
