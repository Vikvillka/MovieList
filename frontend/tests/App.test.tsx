import { cleanup, render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { afterEach, describe, expect, it } from 'vitest'
import App from '../src/App'

const routes: Array<[path: string, heading: string]> = [
  ['/', 'My Movie Collection'],
  ['/search', 'Search'],
  ['/tmdb/603', 'Movie details'],
  ['/library', 'My Library'],
  ['/library/42', 'Library movie details'],
]

const ATTRIBUTION = 'This product uses the TMDB API but is not endorsed or certified by TMDB.'

// Automatic cleanup needs vitest globals, which are disabled in vite.config.ts.
afterEach(() => {
  cleanup()
})

function renderAt(path: string) {
  return render(
    <MemoryRouter initialEntries={[path]}>
      <App />
    </MemoryRouter>,
  )
}

describe('App routes', () => {
  it.each(routes)('renders the page for %s', (path, heading) => {
    renderAt(path)

    expect(screen.getByRole('heading', { name: heading })).toBeInTheDocument()
  })
})

describe('App shell', () => {
  it('shows the navigation on every page', () => {
    renderAt('/library')

    expect(screen.getByRole('link', { name: 'Home' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Search' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Library' })).toHaveAttribute('aria-current', 'page')
  })

  it('shows a not-found message with a link to Home for unknown routes', () => {
    renderAt('/nope')

    expect(screen.getByRole('heading', { name: 'Page not found' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Back to Home' })).toHaveAttribute('href', '/')
  })
})

describe('TMDB attribution', () => {
  it.each(routes)('is rendered on %s', (path) => {
    renderAt(path)

    expect(screen.getByText(ATTRIBUTION)).toBeInTheDocument()
    expect(screen.getByRole('img', { name: 'The Movie Database (TMDB)' })).toBeInTheDocument()
  })
})
