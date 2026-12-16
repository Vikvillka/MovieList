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
  it('hides the rating buttons and explains the rule for Want to Watch', () => {
    render(<RatingControl status="want_to_watch" rating={null} onSave={vi.fn()} />)

    expect(screen.getByText('Ratings require the Watched status.')).toBeInTheDocument()
    expect(screen.queryByRole('button', { name: '5' })).not.toBeInTheDocument()
  })

  it('shows buttons 1 to 10 for a Watched movie and no text input', () => {
    render(<RatingControl status="watched" rating={null} onSave={vi.fn()} />)

    for (let value = 1; value <= 10; value += 1) {
      expect(screen.getByRole('button', { name: String(value) })).toHaveAttribute('aria-pressed', 'false')
    }
    expect(screen.queryByRole('textbox')).not.toBeInTheDocument()
  })

  it('highlights the current rating', () => {
    render(<RatingControl status="watched" rating={7} onSave={vi.fn()} />)

    expect(screen.getByRole('button', { name: '7' })).toHaveAttribute('aria-pressed', 'true')
    expect(screen.getByRole('button', { name: '8' })).toHaveAttribute('aria-pressed', 'false')
  })

  it('saves the clicked rating', async () => {
    const user = userEvent.setup()
    const onSave = vi.fn()
    render(<RatingControl status="watched" rating={null} onSave={onSave} />)

    await user.click(screen.getByRole('button', { name: '8' }))

    expect(onSave).toHaveBeenCalledWith(8)
  })

  it('changes the rating when another number is clicked', async () => {
    const user = userEvent.setup()
    const onSave = vi.fn()
    render(<RatingControl status="watched" rating={6} onSave={onSave} />)

    await user.click(screen.getByRole('button', { name: '9' }))

    expect(onSave).toHaveBeenCalledWith(9)
  })

  it('clears the rating when the current number is clicked again', async () => {
    const user = userEvent.setup()
    const onSave = vi.fn()
    render(<RatingControl status="watched" rating={7} onSave={onSave} />)

    await user.click(screen.getByRole('button', { name: '7' }))

    expect(onSave).toHaveBeenCalledWith(null)
  })
})
