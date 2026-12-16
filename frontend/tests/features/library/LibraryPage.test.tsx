import { cleanup, render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import {
  getLibraryStatistics,
  listLibraryMovies,
  type LibraryMovie,
} from '../../../src/api/libraryApi'
import { getMovie, searchMovies } from '../../../src/api/tmdbApi'
import { LibraryPage } from '../../../src/features/library/LibraryPage'

vi.mock('../../../src/api/libraryApi', () => ({
  listLibraryMovies: vi.fn(),
  getLibraryStatistics: vi.fn(),
}))

// The library must never reach TMDB, so the TMDB API is mocked only to detect calls.
vi.mock('../../../src/api/tmdbApi', () => ({
  searchMovies: vi.fn(),
  getMovie: vi.fn(),
}))

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

function movie(overrides: Partial<LibraryMovie>): LibraryMovie {
  return {
    id: '1',
    source: 'tmdb',
    tmdbId: 1,
    title: 'Dune',
    originalTitle: null,
    releaseYear: 2021,
    posterPath: null,
    overview: null,
    genres: null,
    runtimeMinutes: null,
    tmdbRating: 8,
    status: 'want_to_watch',
    personalRating: null,
    personalNote: null,
    dateAdded: '2026-01-01T00:00:00Z',
    ...overrides,
  }
}

function renderPage() {
  return render(
    <MemoryRouter>
      <LibraryPage />
    </MemoryRouter>,
  )
}

describe('LibraryPage', () => {
  beforeEach(() => {
    vi.mocked(listLibraryMovies).mockResolvedValue([])
    vi.mocked(getLibraryStatistics).mockResolvedValue({
      total: 24,
      wantToWatch: 12,
      watched: 12,
      averagePersonalRating: null,
    })
  })

  it('shows the heading, subtitle, total count, and Add Movie link', async () => {
    renderPage()

    expect(screen.getByRole('heading', { name: 'My Library' })).toBeInTheDocument()
    expect(screen.getByText('Your personal movie collection')).toBeInTheDocument()
    expect(await screen.findByText('24 movies')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Add Movie' })).toHaveAttribute('href', '/search')
  })

  it('loads the library with default status, empty search, and newest-first sort', async () => {
    renderPage()

    await waitFor(() =>
      expect(listLibraryMovies).toHaveBeenLastCalledWith({ status: 'all', q: '', sort: 'added_desc' }),
    )
  })

  it('passes the search text to the API', async () => {
    const user = userEvent.setup()
    renderPage()

    await user.type(screen.getByRole('searchbox', { name: 'Search library' }), 'matrix')

    await waitFor(() =>
      expect(listLibraryMovies).toHaveBeenLastCalledWith({ status: 'all', q: 'matrix', sort: 'added_desc' }),
    )
  })

  it('waits for typing to pause before sending the search text', async () => {
    const user = userEvent.setup()
    renderPage()
    await waitFor(() => expect(listLibraryMovies).toHaveBeenCalledTimes(1))

    await user.type(screen.getByRole('searchbox', { name: 'Search library' }), 'matrix')

    await waitFor(() =>
      expect(listLibraryMovies).toHaveBeenLastCalledWith({ status: 'all', q: 'matrix', sort: 'added_desc' }),
    )
    expect(listLibraryMovies).toHaveBeenCalledTimes(2)
  })

  it('offers status chips without Watching and highlights the selected one', async () => {
    const user = userEvent.setup()
    renderPage()

    expect(screen.getByRole('button', { name: 'All Movies' })).toHaveAttribute('aria-pressed', 'true')
    expect(screen.getByRole('button', { name: 'Want to Watch' })).toBeInTheDocument()
    expect(screen.queryByRole('button', { name: 'Watching' })).not.toBeInTheDocument()

    await user.click(screen.getByRole('button', { name: 'Watched' }))

    await waitFor(() =>
      expect(listLibraryMovies).toHaveBeenLastCalledWith({ status: 'watched', q: '', sort: 'added_desc' }),
    )
    expect(screen.getByRole('button', { name: 'Watched' })).toHaveAttribute('aria-pressed', 'true')
    expect(screen.getByRole('button', { name: 'All Movies' })).toHaveAttribute('aria-pressed', 'false')
  })

  it('passes the sort selection to the API', async () => {
    const user = userEvent.setup()
    renderPage()

    await user.selectOptions(screen.getByRole('combobox', { name: 'Sort' }), 'title_asc')

    await waitFor(() =>
      expect(listLibraryMovies).toHaveBeenLastCalledWith({ status: 'all', q: '', sort: 'title_asc' }),
    )
  })

  it('shows cards that link to details with status and separate ratings', async () => {
    vi.mocked(listLibraryMovies).mockResolvedValue([
      movie({ id: 'abc', title: 'Arrival', status: 'watched', tmdbRating: 7.9, personalRating: 9 }),
    ])
    renderPage()

    const link = await screen.findByRole('link', { name: /Arrival/ })
    expect(link).toHaveAttribute('href', '/library/abc')
    expect(screen.getByTestId('status-badge')).toHaveTextContent('Watched')
    expect(screen.getByTestId('tmdb-rating')).toHaveTextContent('7.9')
    expect(screen.getByTestId('personal-rating')).toHaveTextContent('9/10')
  })

  it('shows an empty-library state with a link to Search', async () => {
    renderPage()

    expect(await screen.findByText('Your library is empty.')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Find movies to add' })).toHaveAttribute('href', '/search')
  })

  it('shows a message when no movies match the filters', async () => {
    const user = userEvent.setup()
    renderPage()

    await user.type(screen.getByRole('searchbox', { name: 'Search library' }), 'zzz')

    expect(await screen.findByText('No movies match your search or filters.')).toBeInTheDocument()
  })

  it('never calls the TMDB API', async () => {
    const user = userEvent.setup()
    renderPage()

    await user.type(screen.getByRole('searchbox', { name: 'Search library' }), 'matrix')
    await screen.findByText('No movies match your search or filters.')

    expect(searchMovies).not.toHaveBeenCalled()
    expect(getMovie).not.toHaveBeenCalled()
  })
})
