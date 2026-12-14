import { apiPatch, apiPost } from './apiClient'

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

export function addTmdbMovie(tmdbId: number): Promise<LibraryMovie> {
  return apiPost<LibraryMovie>('/api/library', { tmdbId })
}

export function updateLibraryMovie(id: string, input: UpdateLibraryMovieInput): Promise<LibraryMovie> {
  return apiPatch<LibraryMovie>(`/api/library/${id}`, input)
}
