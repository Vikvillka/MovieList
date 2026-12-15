import { apiGet, apiPatch, apiPost } from './apiClient'

export interface LibraryMovie {
  id: string
  source: string
  tmdbId: number | null
  title: string
  status: string
  personalRating: number | null
}

export interface ManualMovieInput {
  title: string
  releaseYear: number
}

// Omitted fields are unchanged; an explicit null clears personalRating.
export interface UpdateLibraryMovieInput {
  status?: string
  personalRating?: number | null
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
