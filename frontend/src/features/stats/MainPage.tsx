import { Link } from 'react-router-dom'
import { CollectionBrowser } from '../library/CollectionBrowser'
import { HomeHero } from './HomeHero'
import { StatsPanel } from './StatsPanel'
import './Home.css'

export function MainPage() {
  return (
    <div className="page">
      <HomeHero />
      <StatsPanel />
      <section className="home-collection">
        <div className="page-header">
          <h2>Your Collection</h2>
          <Link to="/library">View all in Library</Link>
        </div>
        <CollectionBrowser
          emptyAction={
            <Link to="/search" className="button-link">
              Discover Movies
            </Link>
          }
        />
      </section>
    </div>
  )
}
