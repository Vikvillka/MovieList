import { cleanup, render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { getLibraryStatistics, listLibraryMovies } from '../../../src/api/libraryApi'
import { MainPage } from '../../../src/features/stats/MainPage'

vi.mock('../../../src/api/libraryApi', () => ({
  getLibraryStatistics: vi.fn(),
  listLibraryMovies: vi.fn(),
}))

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

describe('MainPage', () => {
  it('composes the hero, statistics, and the collection browser', async () => {
    vi.mocked(getLibraryStatistics).mockResolvedValue({
      total: 4,
      wantToWatch: 3,
      watched: 1,
      averagePersonalRating: 8.5,
    })
    vi.mocked(listLibraryMovies).mockResolvedValue([])

    render(
      <MemoryRouter>
        <MainPage />
      </MemoryRouter>,
    )

    expect(screen.getByRole('heading', { name: 'My Movie Collection' })).toBeInTheDocument()
    expect(await screen.findByTestId('stat-total')).toHaveTextContent('4')
    expect(screen.getByRole('searchbox', { name: 'Search library' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'View all in Library' })).toHaveAttribute('href', '/library')
  })

  it('lists the collection newest first by default', async () => {
    vi.mocked(getLibraryStatistics).mockResolvedValue({
      total: 0,
      wantToWatch: 0,
      watched: 0,
      averagePersonalRating: null,
    })
    vi.mocked(listLibraryMovies).mockResolvedValue([])

    render(
      <MemoryRouter>
        <MainPage />
      </MemoryRouter>,
    )

    expect(await screen.findByText('Your library is empty.')).toBeInTheDocument()
    expect(screen.getByRole('combobox', { name: 'Sort' })).toHaveValue('added_desc')
  })
})
