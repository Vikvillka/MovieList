import { Link, Route, Routes } from 'react-router-dom'
import { LibraryPage } from './features/library/LibraryPage'
import { SearchPage } from './features/search/SearchPage'
import { TmdbMovieDetailsPage } from './features/search/TmdbMovieDetailsPage'
import { TmdbAttribution } from './shared/TmdbAttribution'

// Placeholder pages; replaced by feature pages in later tasks.
function MainPage() {
  return <h1>Main page</h1>
}

function LibraryMovieDetailsPage() {
  return <h1>Library movie details</h1>
}

function App() {
  return (
    <>
      <nav>
        <Link to="/">Home</Link> <Link to="/search">Search</Link>{' '}
        <Link to="/library">Library</Link>
      </nav>

      <main>
        <Routes>
          <Route path="/" element={<MainPage />} />
          <Route path="/search" element={<SearchPage />} />
          <Route path="/tmdb/:tmdbId" element={<TmdbMovieDetailsPage />} />
          <Route path="/library" element={<LibraryPage />} />
          <Route path="/library/:id" element={<LibraryMovieDetailsPage />} />
        </Routes>
      </main>

      <footer>
        <TmdbAttribution />
      </footer>
    </>
  )
}

export default App
