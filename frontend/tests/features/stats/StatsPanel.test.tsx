import { cleanup, render, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { getLibraryStatistics } from '../../../src/api/libraryApi'
import { StatsPanel } from '../../../src/features/stats/StatsPanel'

vi.mock('../../../src/api/libraryApi', () => ({ getLibraryStatistics: vi.fn() }))

const mockedGetStatistics = vi.mocked(getLibraryStatistics)

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

describe('StatsPanel', () => {
  it('shows the total, per-status counts, and the average rating', async () => {
    mockedGetStatistics.mockResolvedValue({ total: 5, wantToWatch: 3, watched: 2, averagePersonalRating: 7.5 })

    render(<StatsPanel />)

    expect(await screen.findByTestId('stat-total')).toHaveTextContent('5')
    expect(screen.getByTestId('stat-want-to-watch')).toHaveTextContent('3')
    expect(screen.getByTestId('stat-watched')).toHaveTextContent('2')
    expect(screen.getByTestId('stat-average')).toHaveTextContent('7.5')
  })

  it('shows "Not available" when the average rating is null', async () => {
    mockedGetStatistics.mockResolvedValue({ total: 2, wantToWatch: 2, watched: 0, averagePersonalRating: null })

    render(<StatsPanel />)

    expect(await screen.findByTestId('stat-average')).toHaveTextContent('Not available')
  })

  it('encourages adding the first movie when the library is empty', async () => {
    mockedGetStatistics.mockResolvedValue({ total: 0, wantToWatch: 0, watched: 0, averagePersonalRating: null })

    render(<StatsPanel />)

    expect(await screen.findByText('Your library is empty. Add your first movie to see statistics.')).toBeInTheDocument()
    expect(screen.getByTestId('stat-total')).toHaveTextContent('0')
  })

  it('labels the tiles and never shows a Watching tile', async () => {
    mockedGetStatistics.mockResolvedValue({ total: 5, wantToWatch: 3, watched: 2, averagePersonalRating: 7.5 })

    render(<StatsPanel />)

    await screen.findByTestId('stat-total')
    expect(screen.getByText('Total Movies')).toBeInTheDocument()
    expect(screen.getByText('Want to Watch')).toBeInTheDocument()
    expect(screen.getByText('Watched')).toBeInTheDocument()
    expect(screen.getByText('Average Rating')).toBeInTheDocument()
    expect(screen.queryByText('Watching')).not.toBeInTheDocument()
  })

  it('shows an error message when statistics cannot be loaded', async () => {
    mockedGetStatistics.mockRejectedValue(new Error('network'))

    render(<StatsPanel />)

    expect(await screen.findByRole('alert')).toHaveTextContent('Could not load statistics. Try again.')
  })
})
