import { apiDelete, apiGet, apiPatch, apiPost } from './apiClient'

export interface LibraryMovie {
  id: string
  source: string
  tmdbId: number | null
  title: string
  originalTitle: string | null
  releaseYear: number | null
  posterPath: string | null
  overview: string | null
  genres: string[] | null
  runtimeMinutes: number | null
  tmdbRating: number | null
  status: string
  personalRating: number | null
  personalNote: string | null
  dateAdded: string
}

export interface ManualMovieInput {
  title: string
  releaseYear: number
}

// Omitted fields are unchanged; an explicit null clears a field that can be empty.
// Title, originalTitle, releaseYear, overview, genres, and runtimeMinutes are accepted for manual movies only.
export interface UpdateLibraryMovieInput {
  status?: string
  personalRating?: number | null
  personalNote?: string | null
  title?: string
  originalTitle?: string | null
  releaseYear?: number
  overview?: string | null
  genres?: string[] | null
  runtimeMinutes?: number | null
}

export interface LibraryListParams {
  status: string
  q: string
  sort: string
}

export interface LibraryStatistics {
  total: number
  wantToWatch: number
  watched: number
  averagePersonalRating: number | null
}

export function getLibraryStatistics(): Promise<LibraryStatistics> {
  return apiGet<LibraryStatistics>('/api/library/stats')
}

// Reads the local library only; the backend never calls TMDB for this request.
// An empty q is omitted from the query string.
export function listLibraryMovies(params: LibraryListParams): Promise<LibraryMovie[]> {
  const query = new URLSearchParams({ status: params.status, sort: params.sort })
  if (params.q !== '') {
    query.set('q', params.q)
  }

  return apiGet<LibraryMovie[]>(`/api/library?${query.toString()}`)
}

export function addManualMovie(input: ManualMovieInput): Promise<LibraryMovie> {
  return apiPost<LibraryMovie>('/api/library/manual', input)
}

export function addTmdbMovie(tmdbId: number): Promise<LibraryMovie> {
  return apiPost<LibraryMovie>('/api/library', { tmdbId })
}

export function updateLibraryMovie(id: string, input: UpdateLibraryMovieInput): Promise<LibraryMovie> {
  return apiPatch<LibraryMovie>(`/api/library/${id}`, input)
}

export function getLibraryMovie(id: string): Promise<LibraryMovie> {
  return apiGet<LibraryMovie>(`/api/library/${id}`)
}

export function deleteLibraryMovie(id: string): Promise<void> {
  return apiDelete(`/api/library/${id}`)
}
