import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { ApiError } from '../../../src/api/apiClient'
import { getCollection, searchMovies, type TmdbSearchResult } from '../../../src/api/tmdbApi'
import { SearchPage } from '../../../src/features/search/SearchPage'

vi.mock('../../../src/api/tmdbApi', () => ({ searchMovies: vi.fn(), getCollection: vi.fn() }))
vi.mock('../../../src/api/libraryApi', () => ({ addTmdbMovie: vi.fn(), addManualMovie: vi.fn() }))

const mockedSearch = vi.mocked(searchMovies)

const ROW_TITLES = [
  'Top Rated',
  'New Releases',
  'Thriller',
  'Horror',
  'Drama',
  'Comedy',
  'Sci-Fi',
  'Action',
  'Animation',
]

beforeEach(() => {
  Element.prototype.scrollBy = vi.fn()
  vi.mocked(getCollection).mockResolvedValue([])
})

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

function result(id: number, title: string): TmdbSearchResult {
  return {
    tmdbId: id,
    title,
    originalTitle: title,
    releaseYear: 2000 + id,
    posterPath: null,
    overview: null,
    tmdbRating: 7,
    inLibrary: false,
  }
}

async function searchFor(query: string) {
  const user = userEvent.setup()
  render(
    <MemoryRouter>
      <SearchPage />
    </MemoryRouter>,
  )
  await user.type(screen.getByLabelText('Movie title'), query)
  await user.click(screen.getByRole('button', { name: 'Search' }))
  return user
}

describe('SearchPage', () => {
  it('shows the collection rows in order before any search', async () => {
    render(
      <MemoryRouter>
        <SearchPage />
      </MemoryRouter>,
    )

    const titles = (await screen.findAllByRole('heading', { level: 2 })).map((heading) => heading.textContent)
    expect(titles).toEqual(ROW_TITLES)
    expect(mockedSearch).not.toHaveBeenCalled()
  })

  it('hides the rows after a search and shows them again when the field is cleared', async () => {
    mockedSearch.mockResolvedValue({ page: 1, totalPages: 1, results: [result(1, 'Dune')] })
    const user = await searchFor('dune')
    await screen.findByText('Dune')
    expect(screen.queryByRole('heading', { name: 'Top Rated' })).not.toBeInTheDocument()

    await user.clear(screen.getByLabelText('Movie title'))

    expect(await screen.findByRole('heading', { name: 'Top Rated' })).toBeInTheDocument()
    expect(screen.queryByText('Dune')).not.toBeInTheDocument()
  })

  it('shows the rows again after a failed search when the field is cleared', async () => {
    mockedSearch.mockRejectedValue(new ApiError(503, 'Unavailable', 'TMDB is unavailable.'))
    const user = await searchFor('dune')
    await screen.findByRole('alert')

    await user.clear(screen.getByLabelText('Movie title'))

    expect(await screen.findByRole('heading', { name: 'Top Rated' })).toBeInTheDocument()
  })

  it('shows results as a grid of cards', async () => {
    mockedSearch.mockResolvedValue({
      page: 1,
      totalPages: 1,
      results: [result(1, 'Dune'), result(2, 'Dune: Part Two')],
    })

    await searchFor('dune')

    expect(await screen.findByText('Dune: Part Two')).toBeInTheDocument()
    expect(screen.getAllByRole('listitem')).toHaveLength(2)
  })

  it('shows a loading state while waiting for TMDB', async () => {
    mockedSearch.mockReturnValue(new Promise(() => {}))

    await searchFor('dune')

    expect(await screen.findByText('Searching...')).toBeInTheDocument()
  })

  it('shows an empty state with the manual add path', async () => {
    mockedSearch.mockResolvedValue({ page: 1, totalPages: 0, results: [] })

    await searchFor('zzzz')

    expect(await screen.findByText(/No movies found/)).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Add manually' })).toBeInTheDocument()
  })

  it('shows an error state with the manual add path when TMDB is unavailable', async () => {
    mockedSearch.mockRejectedValue(new ApiError(503, 'Unavailable', 'TMDB is unavailable.'))

    await searchFor('dune')

    expect(await screen.findByRole('alert')).toHaveTextContent('TMDB is unavailable.')
    expect(screen.getByRole('button', { name: 'Add manually' })).toBeInTheDocument()
  })

  it('appends the next page when Load more is used', async () => {
    mockedSearch
      .mockResolvedValueOnce({ page: 1, totalPages: 2, results: [result(1, 'Dune')] })
      .mockResolvedValueOnce({ page: 2, totalPages: 2, results: [result(2, 'Arrival')] })

    const user = await searchFor('film')
    await screen.findByText('Dune')
    await user.click(screen.getByRole('button', { name: 'Load more' }))

    expect(await screen.findByText('Arrival')).toBeInTheDocument()
    expect(screen.getByText('Dune')).toBeInTheDocument()
    expect(mockedSearch).toHaveBeenLastCalledWith('film', 2)
  })

  it('has no sort control', async () => {
    mockedSearch.mockResolvedValue({ page: 1, totalPages: 1, results: [result(1, 'Dune')] })

    await searchFor('dune')
    await screen.findByText('Dune')

    expect(screen.queryByRole('combobox')).not.toBeInTheDocument()
  })
})
