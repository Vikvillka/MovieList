import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { RatingControl } from '../../../src/features/library/RatingControl'

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

describe('RatingControl', () => {
  it('explains that ratings need the Watched status and disables input for Want to Watch', () => {
    render(<RatingControl status="want_to_watch" rating={null} onSave={vi.fn()} />)

    expect(screen.getByText(/Ratings require the Watched status/)).toBeInTheDocument()
    expect(screen.getByRole('textbox', { name: 'Personal rating' })).toBeDisabled()
  })

  it('saves a whole number from 1 to 10 for a Watched movie', async () => {
    const user = userEvent.setup()
    const onSave = vi.fn()
    render(<RatingControl status="watched" rating={null} onSave={onSave} />)

    await user.type(screen.getByRole('textbox', { name: 'Personal rating' }), '8')
    await user.click(screen.getByRole('button', { name: 'Save rating' }))

    expect(onSave).toHaveBeenCalledWith(8)
  })

  it('rejects invalid entries with a message and keeps the previous rating', async () => {
    const user = userEvent.setup()
    const onSave = vi.fn()
    render(<RatingControl status="watched" rating={6} onSave={onSave} />)
    const input = screen.getByRole('textbox', { name: 'Personal rating' })

    for (const invalid of ['0', '11', '7.5', 'abc']) {
      await user.clear(input)
      await user.type(input, invalid)
      await user.click(screen.getByRole('button', { name: 'Save rating' }))

      expect(screen.getByRole('alert')).toHaveTextContent('Enter a whole number from 1 to 10.')
      expect(input).toHaveValue('6')
    }

    expect(onSave).not.toHaveBeenCalled()
  })

  it('clears the rating while the movie stays Watched', async () => {
    const user = userEvent.setup()
    const onSave = vi.fn()
    render(<RatingControl status="watched" rating={7} onSave={onSave} />)

    await user.click(screen.getByRole('button', { name: 'Clear rating' }))

    expect(onSave).toHaveBeenCalledWith(null)
  })
})
