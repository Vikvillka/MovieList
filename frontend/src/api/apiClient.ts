export class ApiError extends Error {
  readonly status: number
  readonly title: string
  readonly detail: string

  constructor(status: number, title: string, detail: string) {
    super(detail)
    this.name = 'ApiError'
    this.status = status
    this.title = title
    this.detail = detail
  }
}

interface ProblemDetails {
  title?: string
  detail?: string
}

// status 0 marks a request that never reached the server.
const NETWORK_ERROR_DETAIL = 'The server could not be reached. Check your connection and try again.'

export async function apiGet<T>(path: string, signal?: AbortSignal): Promise<T> {
  let response: Response
  try {
    response = await fetch(path, { method: 'GET', headers: { Accept: 'application/json' }, signal })
  } catch {
    throw new ApiError(0, 'Network error', NETWORK_ERROR_DETAIL)
  }

  if (!response.ok) {
    const problem = await readProblemDetails(response)
    throw new ApiError(
      response.status,
      problem.title ?? response.statusText,
      problem.detail ?? 'The request failed.',
    )
  }

  return (await response.json()) as T
}

async function readProblemDetails(response: Response): Promise<ProblemDetails> {
  try {
    return (await response.json()) as ProblemDetails
  } catch {
    return {}
  }
}
