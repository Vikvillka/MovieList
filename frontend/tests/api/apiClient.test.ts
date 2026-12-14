import { afterEach, describe, expect, it, vi } from 'vitest'
import { ApiError, apiGet } from '../../src/api/apiClient'

describe('apiGet', () => {
  afterEach(() => {
    vi.restoreAllMocks()
  })

  it('parses a JSON success response', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(
      new Response(JSON.stringify({ id: 1, title: 'Dune' }), {
        status: 200,
        headers: { 'Content-Type': 'application/json' },
      }),
    )

    await expect(apiGet<{ id: number; title: string }>('/api/library')).resolves.toEqual({
      id: 1,
      title: 'Dune',
    })
  })

  it('maps an RFC 7807 ProblemDetails response to ApiError', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(
      new Response(
        JSON.stringify({
          type: 'about:blank',
          title: 'Not Found',
          status: 404,
          detail: 'Movie 7 was not found.',
        }),
        {
          status: 404,
          headers: { 'Content-Type': 'application/problem+json' },
        },
      ),
    )

    const error = await apiGet('/api/library/7').catch((e: unknown) => e)

    expect(error).toBeInstanceOf(ApiError)
    expect(error).toMatchObject({ status: 404, detail: 'Movie 7 was not found.' })
  })

  it('maps a network failure to ApiError', async () => {
    vi.spyOn(globalThis, 'fetch').mockRejectedValue(new TypeError('Failed to fetch'))

    const error = await apiGet('/api/library').catch((e: unknown) => e)

    expect(error).toBeInstanceOf(ApiError)
    expect(error).toMatchObject({ status: 0 })
  })
})
