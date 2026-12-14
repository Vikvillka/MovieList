import { apiGet, apiPatch, apiPost } from './apiClient'

export interface LibraryMovie {
  id: string
  source: string
  tmdbId: number | null
  title: string
  status: string
  personalRating: number | null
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

// Reads the local library only; the backend never calls TMDB for this request.
// An empty q is omitted from the query string.
export function listLibraryMovies(params: LibraryListParams): Promise<LibraryMovie[]> {
  const query = new URLSearchParams({ status: params.status, sort: params.sort })
  if (params.q !== '') {
    query.set('q', params.q)
  }

  return apiGet<LibraryMovie[]>(`/api/library?${query.toString()}`)
}

export function addTmdbMovie(tmdbId: number): Promise<LibraryMovie> {
  return apiPost<LibraryMovie>('/api/library', { tmdbId })
}

export function updateLibraryMovie(id: string, input: UpdateLibraryMovieInput): Promise<LibraryMovie> {
  return apiPatch<LibraryMovie>(`/api/library/${id}`, input)
}
