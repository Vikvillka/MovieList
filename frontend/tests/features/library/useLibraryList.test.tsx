import { cleanup, renderHook, waitFor } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError } from '../../../src/api/apiClient'
import { listLibraryMovies, type LibraryMovie } from '../../../src/api/libraryApi'
import { useLibraryList } from '../../../src/features/library/useLibraryList'

vi.mock('../../../src/api/libraryApi', () => ({ listLibraryMovies: vi.fn() }))

const mockedList = vi.mocked(listLibraryMovies)

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

function movie(id: string, title: string): LibraryMovie {
  return {
    id,
    source: 'tmdb',
    tmdbId: 1,
    title,
    originalTitle: null,
    releaseYear: 2000,
    posterPath: null,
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

describe('useLibraryList', () => {
  it('loads movies for the given status, search, and sort', async () => {
    mockedList.mockResolvedValue([movie('1', 'Dune')])

    const { result } = renderHook(() => useLibraryList({ status: 'watched', q: 'du', sort: 'title_asc' }))

    expect(result.current.loading).toBe(true)
    await waitFor(() => expect(result.current.loading).toBe(false))
    expect(mockedList).toHaveBeenCalledWith({ status: 'watched', q: 'du', sort: 'title_asc' })
    expect(result.current.movies).toEqual([movie('1', 'Dune')])
    expect(result.current.error).toBeNull()
  })

  it('exposes the API error detail', async () => {
    mockedList.mockRejectedValue(new ApiError(500, 'Server error', 'Storage failed.'))

    const { result } = renderHook(() => useLibraryList({ status: 'all', q: '', sort: 'added_desc' }))

    await waitFor(() => expect(result.current.error).toBe('Storage failed.'))
  })

  it('ignores a response for a query that was replaced', async () => {
    let resolveFirst: (value: LibraryMovie[]) => void = () => {}
    mockedList.mockReturnValueOnce(new Promise((resolve) => (resolveFirst = resolve)))
    mockedList.mockResolvedValueOnce([movie('2', 'Arrival')])

    const { result, rerender } = renderHook((params) => useLibraryList(params), {
      initialProps: { status: 'all', q: 'a', sort: 'added_desc' },
    })
    rerender({ status: 'all', q: 'ar', sort: 'added_desc' })
    await waitFor(() => expect(result.current.movies).toEqual([movie('2', 'Arrival')]))

    resolveFirst([movie('1', 'Stale')])
    await Promise.resolve()

    expect(result.current.movies).toEqual([movie('2', 'Arrival')])
  })
})
