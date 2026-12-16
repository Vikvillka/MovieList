import { Link, Route, Routes } from 'react-router-dom'
import { LibraryMovieDetailsPage } from './features/library/LibraryMovieDetailsPage'
import { LibraryPage } from './features/library/LibraryPage'
import { SearchPage } from './features/search/SearchPage'
import { TmdbMovieDetailsPage } from './features/search/TmdbMovieDetailsPage'
import { MainPage } from './features/stats/MainPage'
import { AppShell } from './shared/layout/AppShell'

function NotFoundPage() {
  return (
    <section className="page">
      <h1>Page not found</h1>
      <p>
        <Link to="/">Back to Home</Link>
      </p>
    </section>
  )
}

function App() {
  return (
    <Routes>
      <Route element={<AppShell />}>
        <Route path="/" element={<MainPage />} />
        <Route path="/search" element={<SearchPage />} />
        <Route path="/tmdb/:tmdbId" element={<TmdbMovieDetailsPage />} />
        <Route path="/library" element={<LibraryPage />} />
        <Route path="/library/:id" element={<LibraryMovieDetailsPage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  )
}

export default App
