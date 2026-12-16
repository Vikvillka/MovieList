import { cleanup, render, screen } from '@testing-library/react'
import { afterEach, describe, expect, it } from 'vitest'
import { PosterGrid } from '../../../src/shared/cards/PosterGrid'
import { StatusBadge } from '../../../src/shared/cards/StatusBadge'

afterEach(() => {
  cleanup()
})

describe('PosterGrid', () => {
  it('renders each child as a list item', () => {
    render(
      <PosterGrid>
        <div>one</div>
        <div>two</div>
      </PosterGrid>,
    )

    expect(screen.getAllByRole('listitem')).toHaveLength(2)
  })
})

describe('StatusBadge', () => {
  it('shows Want to Watch and Watched labels', () => {
    const { rerender } = render(<StatusBadge status="want_to_watch" />)
    expect(screen.getByText('Want to Watch')).toBeInTheDocument()

    rerender(<StatusBadge status="watched" />)
    expect(screen.getByText('Watched')).toBeInTheDocument()
  })

  it('never shows Watching', () => {
    render(<StatusBadge status="want_to_watch" />)

    expect(screen.queryByText(/^Watching$/)).not.toBeInTheDocument()
  })
})
