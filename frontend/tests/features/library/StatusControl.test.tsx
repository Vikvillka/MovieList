import { cleanup, render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { StatusControl } from '../../../src/features/library/StatusControl'

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
  vi.clearAllMocks()
})

describe('StatusControl', () => {
  it('highlights the current status', () => {
    render(<StatusControl status="watched" onChange={vi.fn()} />)

    expect(screen.getByRole('button', { name: 'Watched' })).toHaveAttribute('aria-pressed', 'true')
    expect(screen.getByRole('button', { name: 'Want to Watch' })).toHaveAttribute('aria-pressed', 'false')
  })

  it('reports the newly selected status', async () => {
    const user = userEvent.setup()
    const onChange = vi.fn()
    render(<StatusControl status="want_to_watch" onChange={onChange} />)

    await user.click(screen.getByRole('button', { name: 'Watched' }))

    expect(onChange).toHaveBeenCalledWith('watched')
  })

  it('reports nothing when the current status is selected again', async () => {
    const user = userEvent.setup()
    const onChange = vi.fn()
    render(<StatusControl status="watched" onChange={onChange} />)

    await user.click(screen.getByRole('button', { name: 'Watched' }))

    expect(onChange).not.toHaveBeenCalled()
  })
})
