import { cleanup, render, screen } from '@testing-library/react'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { afterEach, describe, expect, it } from 'vitest'
import { AppShell } from '../../../src/shared/layout/AppShell'

const ATTRIBUTION = 'This product uses the TMDB API but is not endorsed or certified by TMDB.'

afterEach(() => {
  cleanup()
})

function renderAt(path: string) {
  return render(
    <MemoryRouter initialEntries={[path]}>
      <Routes>
        <Route element={<AppShell />}>
          <Route path="*" element={<p>content</p>} />
        </Route>
      </Routes>
    </MemoryRouter>,
  )
}

function activeLabels() {
  return screen
    .getAllByRole('link')
    .filter((link) => link.getAttribute('aria-current') === 'page')
    .map((link) => link.textContent?.trim())
}

describe('AppShell', () => {
  it('shows the logo and the Home, Search, and Library links only', () => {
    renderAt('/')

    expect(screen.getByText('MovieList')).toBeInTheDocument()
    expect(screen.getAllByRole('link', { name: 'Home' })).not.toHaveLength(0)
    expect(screen.getAllByRole('link', { name: 'Search' })).not.toHaveLength(0)
    expect(screen.getAllByRole('link', { name: 'Library' })).not.toHaveLength(0)
    expect(screen.queryByText('Settings')).not.toBeInTheDocument()
  })

  it('renders the page content and the TMDB attribution', () => {
    renderAt('/library')

    expect(screen.getByText('content')).toBeInTheDocument()
    expect(screen.getByText(ATTRIBUTION)).toBeInTheDocument()
  })

  it.each([
    ['/', 'Home'],
    ['/search', 'Search'],
    ['/tmdb/1', 'Search'],
    ['/library', 'Library'],
    ['/library/abc', 'Library'],
  ])('highlights the matching item for %s', (path, label) => {
    renderAt(path)

    const labels = new Set(activeLabels())
    expect(labels).toEqual(new Set([label]))
  })
})
