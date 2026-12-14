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
  it('shows the current status', () => {
    render(<StatusControl status="watched" onChange={vi.fn()} />)

    expect(screen.getByRole('combobox', { name: 'Status' })).toHaveValue('watched')
  })

  it('reports the newly selected status', async () => {
    const user = userEvent.setup()
    const onChange = vi.fn()
    render(<StatusControl status="want_to_watch" onChange={onChange} />)

    await user.selectOptions(screen.getByRole('combobox', { name: 'Status' }), 'watched')

    expect(onChange).toHaveBeenCalledWith('watched')
  })
})
