import { cleanup, render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { listLibraryMovies } from '../../../src/api/libraryApi'
import { getMovie, searchMovies } from '../../../src/api/tmdbApi'
import { LibraryPage } from '../../../src/features/library/LibraryPage'

vi.mock('../../../src/api/libraryApi', () => ({
  listLibraryMovies: vi.fn(),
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

describe('LibraryPage', () => {
  beforeEach(() => {
    vi.mocked(listLibraryMovies).mockResolvedValue([])
  })

  it('loads the library with default status, empty search, and newest-first sort', async () => {
    render(<LibraryPage />)

    await waitFor(() =>
      expect(listLibraryMovies).toHaveBeenLastCalledWith({ status: 'all', q: '', sort: 'added_desc' }),
    )
  })

  it('passes the search text to the API', async () => {
    const user = userEvent.setup()
    render(<LibraryPage />)

    await user.type(screen.getByRole('searchbox', { name: 'Search library' }), 'matrix')

    await waitFor(() =>
      expect(listLibraryMovies).toHaveBeenLastCalledWith({ status: 'all', q: 'matrix', sort: 'added_desc' }),
    )
  })

  it('waits for typing to pause before sending the search text', async () => {
    const user = userEvent.setup()
    render(<LibraryPage />)
    await waitFor(() => expect(listLibraryMovies).toHaveBeenCalledTimes(1))

    await user.type(screen.getByRole('searchbox', { name: 'Search library' }), 'matrix')

    await waitFor(() =>
      expect(listLibraryMovies).toHaveBeenLastCalledWith({ status: 'all', q: 'matrix', sort: 'added_desc' }),
    )
    expect(listLibraryMovies).toHaveBeenCalledTimes(2)
  })

  it('passes the status and sort selections to the API', async () => {
    const user = userEvent.setup()
    render(<LibraryPage />)

    await user.selectOptions(screen.getByRole('combobox', { name: 'Status' }), 'watched')
    await waitFor(() =>
      expect(listLibraryMovies).toHaveBeenLastCalledWith({ status: 'watched', q: '', sort: 'added_desc' }),
    )

    await user.selectOptions(screen.getByRole('combobox', { name: 'Sort' }), 'title_asc')
    await waitFor(() =>
      expect(listLibraryMovies).toHaveBeenLastCalledWith({ status: 'watched', q: '', sort: 'title_asc' }),
    )
  })

  it('shows a message when no movies match the filters', async () => {
    const user = userEvent.setup()
    render(<LibraryPage />)

    await user.type(screen.getByRole('searchbox', { name: 'Search library' }), 'zzz')

    expect(await screen.findByText('No movies match your search or filters.')).toBeInTheDocument()
  })

  it('never calls the TMDB API', async () => {
    const user = userEvent.setup()
    render(<LibraryPage />)

    await user.type(screen.getByRole('searchbox', { name: 'Search library' }), 'matrix')
    await screen.findByText('No movies match your search or filters.')

    expect(searchMovies).not.toHaveBeenCalled()
    expect(getMovie).not.toHaveBeenCalled()
  })
})
