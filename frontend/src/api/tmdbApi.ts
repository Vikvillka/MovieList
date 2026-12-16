import { apiGet } from './apiClient'

export interface TmdbSearchResult {
  tmdbId: number
  title: string
  originalTitle: string | null
  releaseYear: number | null
  posterPath: string | null
  overview: string | null
  tmdbRating: number | null
  inLibrary: boolean
}

export interface TmdbMovie extends Omit<TmdbSearchResult, 'inLibrary'> {
  genres: string[]
  runtimeMinutes: number | null
}

export interface TmdbSearchPage {
  page: number
  totalPages: number
  results: TmdbSearchResult[]
}

export function searchMovies(query: string, page: number): Promise<TmdbSearchPage> {
  return apiGet<TmdbSearchPage>(`/api/tmdb/search?query=${encodeURIComponent(query)}&page=${page}`)
}

export function getMovie(tmdbId: number): Promise<TmdbMovie> {
  return apiGet<TmdbMovie>(`/api/tmdb/movies/${tmdbId}`)
}

export async function getCollection(key: string): Promise<TmdbSearchResult[]> {
  const collection = await apiGet<{ key: string; results: TmdbSearchResult[] }>(
    `/api/tmdb/collections/${encodeURIComponent(key)}`,
  )
  return collection.results
}
