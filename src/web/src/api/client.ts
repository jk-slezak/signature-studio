import type { ProblemDetails } from './types.ts'

export class ApiError extends Error {
  readonly status: number
  readonly problem: ProblemDetails | null

  constructor(status: number, statusText: string, problem: ProblemDetails | null) {
    super(problem?.detail ?? problem?.title ?? (statusText || `Request failed with status ${status}`))
    this.name = 'ApiError'
    this.status = status
    this.problem = problem
  }
}

export async function requestJson<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(path, {
    ...init,
    headers: { Accept: 'application/json', ...init?.headers },
  })

  if (!response.ok) {
    throw new ApiError(response.status, response.statusText, await readProblem(response))
  }

  return (await response.json()) as T
}

export function postJson<T>(path: string, body: unknown, init?: RequestInit): Promise<T> {
  return requestJson<T>(path, {
    ...init,
    method: 'POST',
    headers: { 'Content-Type': 'application/json', ...init?.headers },
    body: JSON.stringify(body),
  })
}

async function readProblem(response: Response): Promise<ProblemDetails | null> {
  try {
    return (await response.json()) as ProblemDetails
  } catch {
    return null
  }
}
