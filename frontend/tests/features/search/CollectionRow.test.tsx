import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { ApiError } from '../../../src/api/apiClient'
import { getCollection, type TmdbSearchResult } from '../../../src/api/tmdbApi'
import { CollectionRow } from '../../../src/features/search/CollectionRow'

vi.mock('../../../src/api/tmdbApi', () => ({ getCollection: vi.fn() }))
vi.mock('../../../src/api/libraryApi', () => ({ addTmdbMovie: vi.fn() }))

const mockedGetCollection = vi.mocked(getCollection)

beforeEach(() => {
  // jsdom does not implement scrolling.
  Element.prototype.scrollBy = vi.fn()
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

function renderRow() {
  return render(
    <MemoryRouter>
      <CollectionRow collectionKey="horror" title="Horror" />
    </MemoryRouter>,
  )
}

describe('CollectionRow', () => {
  it('shows the title and a card for each movie', async () => {
    mockedGetCollection.mockResolvedValue([result(1, 'Alien'), result(2, 'Scream')])

    renderRow()

    expect(screen.getByRole('heading', { name: 'Horror' })).toBeInTheDocument()
    expect(await screen.findByText('Alien')).toBeInTheDocument()
    expect(screen.getByText('Scream')).toBeInTheDocument()
    expect(mockedGetCollection).toHaveBeenCalledWith('horror')
  })

  it('shows a loading state while the row loads', () => {
    mockedGetCollection.mockReturnValue(new Promise(() => {}))

    renderRow()

    expect(screen.getByText('Loading...')).toBeInTheDocument()
  })

  it('shows an error with Try again that reloads only this row', async () => {
    const user = userEvent.setup()
    mockedGetCollection
      .mockRejectedValueOnce(new ApiError(503, 'Unavailable', 'TMDB is unavailable.'))
      .mockResolvedValueOnce([result(1, 'Alien')])

    renderRow()

    expect(await screen.findByRole('alert')).toHaveTextContent('TMDB is unavailable.')
    await user.click(screen.getByRole('button', { name: 'Try again' }))

    expect(await screen.findByText('Alien')).toBeInTheDocument()
    expect(screen.queryByRole('alert')).not.toBeInTheDocument()
  })

  it('shows a short message when the row is empty', async () => {
    mockedGetCollection.mockResolvedValue([])

    renderRow()

    expect(await screen.findByText('No movies to show.')).toBeInTheDocument()
  })

  it('scrolls the row with the arrow buttons', async () => {
    const user = userEvent.setup()
    mockedGetCollection.mockResolvedValue([result(1, 'Alien')])
    renderRow()
    await screen.findByText('Alien')

    await user.click(screen.getByRole('button', { name: 'Scroll right' }))
    expect(Element.prototype.scrollBy).toHaveBeenLastCalledWith(
      expect.objectContaining({ left: expect.any(Number), behavior: 'smooth' }),
    )
    const rightArg = vi.mocked(Element.prototype.scrollBy).mock.calls.at(-1)?.[0] as ScrollToOptions

    await user.click(screen.getByRole('button', { name: 'Scroll left' }))
    const leftArg = vi.mocked(Element.prototype.scrollBy).mock.calls.at(-1)?.[0] as ScrollToOptions

    expect(rightArg.left).toBeGreaterThan(0)
    expect(leftArg.left).toBeLessThan(0)
  })
})
