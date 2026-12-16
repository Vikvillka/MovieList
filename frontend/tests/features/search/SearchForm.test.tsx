import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { getCollection, searchMovies } from '../../../src/api/tmdbApi'
import { SearchPage } from '../../../src/features/search/SearchPage'

vi.mock('../../../src/api/tmdbApi', () => ({ searchMovies: vi.fn(), getCollection: vi.fn() }))

const mockedSearch = vi.mocked(searchMovies)

beforeEach(() => {
  vi.mocked(getCollection).mockResolvedValue([])
})

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

function renderSearchPage() {
  return render(
    <MemoryRouter>
      <SearchPage />
    </MemoryRouter>,
  )
}

describe('SearchForm', () => {
  it('shows a validation message and does not call the API for a whitespace-only query', async () => {
    const user = userEvent.setup()
    renderSearchPage()

    await user.type(screen.getByRole('textbox', { name: 'Movie title' }), '   ')
    await user.click(screen.getByRole('button', { name: 'Search' }))

    expect(screen.getByText('Enter a movie title to search.')).toBeInTheDocument()
    expect(mockedSearch).not.toHaveBeenCalled()
  })

  it('shows an empty-results message when TMDB finds no movies', async () => {
    const user = userEvent.setup()
    mockedSearch.mockResolvedValue({ page: 1, totalPages: 1, results: [] })
    renderSearchPage()

    await user.type(screen.getByRole('textbox', { name: 'Movie title' }), 'zzzz')
    await user.click(screen.getByRole('button', { name: 'Search' }))

    expect(await screen.findByText(/No movies found/)).toBeInTheDocument()
  })
})
