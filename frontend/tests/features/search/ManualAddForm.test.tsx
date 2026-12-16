import { cleanup, render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { addManualMovie } from '../../../src/api/libraryApi'
import { ApiError } from '../../../src/api/apiClient'
import { getCollection, searchMovies } from '../../../src/api/tmdbApi'
import { ManualAddForm } from '../../../src/features/search/ManualAddForm'
import { SearchPage } from '../../../src/features/search/SearchPage'

vi.mock('../../../src/api/libraryApi', () => ({
  addManualMovie: vi.fn(),
  addTmdbMovie: vi.fn(),
}))

vi.mock('../../../src/api/tmdbApi', () => ({
  searchMovies: vi.fn(),
  getMovie: vi.fn(),
  getCollection: vi.fn(),
}))

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

describe('ManualAddForm', () => {
  beforeEach(() => {
    vi.mocked(addManualMovie).mockResolvedValue({
      id: 'movie-1',
      source: 'manual',
      tmdbId: null,
      title: 'Dune',
      status: 'want_to_watch',
      personalRating: null,
    })
  })

  it('blocks save and asks for a title when the title is missing', async () => {
    const user = userEvent.setup()
    render(<ManualAddForm />)

    await user.type(screen.getByLabelText('Release year'), '2021')
    await user.click(screen.getByRole('button', { name: 'Save to library' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Enter a title.')
    expect(addManualMovie).not.toHaveBeenCalled()
  })

  it('blocks save and asks for a year when the year is missing', async () => {
    const user = userEvent.setup()
    render(<ManualAddForm />)

    await user.type(screen.getByLabelText('Title'), 'Dune')
    await user.click(screen.getByRole('button', { name: 'Save to library' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Enter a release year from 1880 to 2100.')
    expect(addManualMovie).not.toHaveBeenCalled()
  })

  it('blocks save when the year is outside the allowed range', async () => {
    const user = userEvent.setup()
    render(<ManualAddForm />)

    await user.type(screen.getByLabelText('Title'), 'Dune')
    await user.type(screen.getByLabelText('Release year'), '2101')
    await user.click(screen.getByRole('button', { name: 'Save to library' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Enter a release year from 1880 to 2100.')
    expect(addManualMovie).not.toHaveBeenCalled()
  })

  it('submits valid input and confirms the movie was added as Want to Watch', async () => {
    const user = userEvent.setup()
    render(<ManualAddForm />)

    await user.type(screen.getByLabelText('Title'), 'Dune')
    await user.type(screen.getByLabelText('Release year'), '2021')
    await user.click(screen.getByRole('button', { name: 'Save to library' }))

    expect(addManualMovie).toHaveBeenCalledWith({ title: 'Dune', releaseYear: 2021 })
    expect(await screen.findByText('Added to your library as Want to Watch.')).toBeInTheDocument()
  })

  it('shows the server message when the save fails', async () => {
    vi.mocked(addManualMovie).mockRejectedValue(new ApiError(400, 'Invalid manual movie', 'Title is required.'))
    const user = userEvent.setup()
    render(<ManualAddForm />)

    await user.type(screen.getByLabelText('Title'), 'Dune')
    await user.type(screen.getByLabelText('Release year'), '2021')
    await user.click(screen.getByRole('button', { name: 'Save to library' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Title is required.')
  })
})

describe('SearchPage manual add path', () => {
  beforeEach(() => {
    vi.mocked(getCollection).mockResolvedValue([])
  })

  it('offers the manual form when the search returns no results', async () => {
    vi.mocked(searchMovies).mockResolvedValue({ page: 1, totalPages: 0, results: [] })
    const user = userEvent.setup()
    render(<SearchPage />)

    await user.type(screen.getByLabelText('Movie title'), 'Unknown film')
    await user.click(screen.getByRole('button', { name: 'Search' }))

    const addManually = await screen.findByRole('button', { name: 'Add manually' })
    await user.click(addManually)
    expect(screen.getByLabelText('Release year')).toBeInTheDocument()
  })

  it('offers the manual form when TMDB is unavailable', async () => {
    vi.mocked(searchMovies).mockRejectedValue(
      new ApiError(503, 'TMDB unavailable', 'TMDB cannot be reached right now. Try again later.'),
    )
    const user = userEvent.setup()
    render(<SearchPage />)

    await user.type(screen.getByLabelText('Movie title'), 'Dune')
    await user.click(screen.getByRole('button', { name: 'Search' }))

    await waitFor(() => expect(screen.getByRole('button', { name: 'Add manually' })).toBeInTheDocument())
  })

  it('does not offer the manual form before a search is made', () => {
    render(<SearchPage />)

    expect(screen.queryByRole('button', { name: 'Add manually' })).not.toBeInTheDocument()
  })
})
