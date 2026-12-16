import { Link, Outlet, useLocation } from 'react-router-dom'
import { FilmIcon } from '../icons'
import { TmdbAttribution } from '../TmdbAttribution'
import { NAV_ITEMS, isNavItemActive } from './navItems'
import './AppShell.css'

export function AppShell() {
  const { pathname } = useLocation()

  return (
    <div className="app-shell">
      <aside className="app-shell__nav">
        <Link to="/" className="app-shell__logo">
          <FilmIcon />
          <span className="app-shell__logo-text">MovieList</span>
        </Link>
        <nav aria-label="Main">
          <ul>
            {NAV_ITEMS.map((item) => {
              const active = isNavItemActive(item, pathname)
              return (
                <li key={item.to}>
                  <Link
                    to={item.to}
                    className={active ? 'nav-link nav-link--active' : 'nav-link'}
                    aria-current={active ? 'page' : undefined}
                  >
                    {item.icon}
                    <span className="nav-link__label">{item.label}</span>
                  </Link>
                </li>
              )
            })}
          </ul>
        </nav>
      </aside>

      <div className="app-shell__content">
        <main>
          <Outlet />
        </main>
        <footer className="app-shell__footer">
          <TmdbAttribution />
        </footer>
      </div>
    </div>
  )
}
