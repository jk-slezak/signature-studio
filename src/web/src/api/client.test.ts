import { http, HttpResponse } from 'msw/http'
import { describe, expect, it } from 'vitest'
import { problemResponse, server } from '../test/server.ts'
import { ApiError, postJson, requestJson } from './client.ts'

describe('requestJson', () => {
  it('returns the parsed JSON body of a successful response', async () => {
    server.use(http.get('/api/thing', () => HttpResponse.json({ name: 'thing' })))

    await expect(requestJson('/api/thing')).resolves.toEqual({ name: 'thing' })
  })

  it('throws an ApiError carrying the problem details of a failed response', async () => {
    server.use(
      http.get('/api/thing', () =>
        problemResponse({ status: 404, title: 'User not found', detail: "No user with id 'x' exists." }),
      ),
    )

    const error = await requestJson('/api/thing').catch((caught: unknown) => caught)

    expect(error).toBeInstanceOf(ApiError)
    expect(error).toMatchObject({ status: 404, message: "No user with id 'x' exists." })
  })

  it('falls back to the status text when the error body is not JSON', async () => {
    server.use(
      http.get('/api/thing', () => new HttpResponse('upstream down', { status: 502, statusText: 'Bad Gateway' })),
    )

    await expect(requestJson('/api/thing')).rejects.toMatchObject({ status: 502, message: 'Bad Gateway', problem: null })
  })
})

describe('postJson', () => {
  it('sends the body as JSON', async () => {
    server.use(http.post('/api/echo', async ({ request }) => HttpResponse.json(await request.json())))

    await expect(postJson('/api/echo', { userId: 'ada' })).resolves.toEqual({ userId: 'ada' })
  })
})
