import type { ReactElement } from 'react'
import { HomeIcon, LibraryIcon, SearchIcon } from '../icons'

export interface NavItem {
  label: string
  to: string
  icon: ReactElement
  // Route prefixes that keep this item highlighted.
  prefixes: string[]
}

export const NAV_ITEMS: NavItem[] = [
  { label: 'Home', to: '/', icon: <HomeIcon />, prefixes: [] },
  { label: 'Search', to: '/search', icon: <SearchIcon />, prefixes: ['/search', '/tmdb'] },
  { label: 'Library', to: '/library', icon: <LibraryIcon />, prefixes: ['/library'] },
]

export function isNavItemActive(item: NavItem, pathname: string): boolean {
  if (item.to === '/') {
    return pathname === '/'
  }

  return item.prefixes.some((prefix) => pathname === prefix || pathname.startsWith(`${prefix}/`))
}
