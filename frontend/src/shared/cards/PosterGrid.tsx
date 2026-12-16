import type { ReactNode } from 'react'
import './MovieCard.css'

interface PosterGridProps {
  children: ReactNode[] | ReactNode
}

export function PosterGrid({ children }: PosterGridProps) {
  const items = Array.isArray(children) ? children : [children]

  return (
    <ul className="poster-grid">
      {items.map((child, index) => (
        <li key={index}>{child}</li>
      ))}
    </ul>
  )
}
