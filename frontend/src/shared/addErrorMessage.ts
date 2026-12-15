import { ApiError } from '../api/apiClient'

export const ALREADY_IN_LIBRARY_MESSAGE = 'This movie is already in your library'

/** Maps an add-to-library failure to user text; 409 always means the movie is already held. */
export function describeAddError(err: unknown, fallback: string): string {
  if (err instanceof ApiError && err.status === 409) {
    return ALREADY_IN_LIBRARY_MESSAGE
  }
  return err instanceof ApiError ? err.detail : fallback
}
