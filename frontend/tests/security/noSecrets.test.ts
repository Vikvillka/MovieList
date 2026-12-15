import { existsSync, readdirSync, readFileSync, statSync } from 'node:fs'
import { join } from 'node:path'
import { describe, expect, it } from 'vitest'

// Vitest runs from the frontend folder.
const frontendRoot = process.cwd()

// The TMDB token stays on the backend; the browser never sees it (FR-041).
const FORBIDDEN_PATTERNS = [/authorization/i, /bearer\s/i, /ReadAccessToken/, /TMDB_?(TOKEN|API_?KEY|READ)/i, /VITE_TMDB/i]

function listFiles(directory: string): string[] {
  return readdirSync(directory).flatMap((name) => {
    const path = join(directory, name)
    return statSync(path).isDirectory() ? listFiles(path) : [path]
  })
}

function scan(directory: string): string[] {
  return listFiles(directory).filter((file) => {
    const content = readFileSync(file, 'utf8')
    return FORBIDDEN_PATTERNS.some((pattern) => pattern.test(content))
  })
}

describe('frontend secrets', () => {
  it('has no TMDB token or Authorization header in the source', () => {
    expect(scan(join(frontendRoot, 'src'))).toEqual([])
  })

  it('has no TMDB token or Authorization header in the build output when a build exists', () => {
    const dist = join(frontendRoot, 'dist')
    if (!existsSync(dist)) {
      return
    }

    expect(scan(dist)).toEqual([])
  })
})
