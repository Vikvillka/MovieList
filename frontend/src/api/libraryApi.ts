import { apiPost } from './apiClient'

export interface LibraryMovie {
  id: string
  source: string
  tmdbId: number | null
  title: string
  status: string
}

export function addTmdbMovie(tmdbId: number): Promise<LibraryMovie> {
  return apiPost<LibraryMovie>('/api/library', { tmdbId })
}
