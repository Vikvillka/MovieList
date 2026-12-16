import { cleanup, render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { listLibraryMovies, type LibraryMovie } from '../../../src/api/libraryApi'
import { HomeHero } from '../../../src/features/stats/HomeHero'

vi.mock('../../../src/api/libraryApi', () => ({ listLibraryMovies: vi.fn() }))

const mockedList = vi.mocked(listLibraryMovies)

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

function movie(id: number, posterPath: string | null): LibraryMovie {
  return {
    id: String(id),
    source: 'tmdb',
    tmdbId: id,
    title: `Movie ${id}`,
    originalTitle: null,
    releaseYear: 2000,
    posterPath,
    overview: null,
    genres: null,
    runtimeMinutes: null,
    tmdbRating: null,
    status: 'want_to_watch',
    personalRating: null,
    personalNote: null,
    dateAdded: '2026-01-01T00:00:00Z',
  }
}

function renderHero() {
  return render(
    <MemoryRouter>
      <HomeHero />
    </MemoryRouter>,
  )
}

describe('HomeHero', () => {
  it('shows the heading, welcome text, and a Discover Movies link to search', async () => {
    mockedList.mockResolvedValue([])

    renderHero()

    expect(screen.getByRole('heading', { name: 'My Movie Collection' })).toBeInTheDocument()
    expect(screen.getByText('Track, discover and enjoy your favorite movies')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Discover Movies' })).toHaveAttribute('href', '/search')
  })

  it('builds a collage from at most 8 library posters and skips movies without one', async () => {
    const movies = Array.from({ length: 12 }, (_, index) => movie(index, `/p${index}.jpg`))
    movies[0] = movie(0, null)
    mockedList.mockResolvedValue(movies)

    renderHero()

    const posters = await screen.findAllByTestId('hero-poster')
    expect(posters).toHaveLength(8)
    expect(posters[0]).toHaveAttribute('src', expect.stringContaining('/p1.jpg'))
    expect(mockedList).toHaveBeenCalledWith({ status: 'all', q: '', sort: 'added_desc' })
  })

  it('falls back to a gradient when the library has no posters', async () => {
    mockedList.mockResolvedValue([movie(1, null)])

    renderHero()

    expect(await screen.findByTestId('hero-fallback')).toBeInTheDocument()
    expect(screen.queryByTestId('hero-poster')).not.toBeInTheDocument()
  })

  it('falls back to a gradient when the library cannot be loaded', async () => {
    mockedList.mockRejectedValue(new Error('network'))

    renderHero()

    expect(await screen.findByTestId('hero-fallback')).toBeInTheDocument()
  })
})
