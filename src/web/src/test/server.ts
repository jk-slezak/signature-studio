import { http, HttpResponse } from 'msw/http'
import { setupServer } from 'msw/node'
import type { ProblemDetails } from '../api/types.ts'
import { renderedSignatureHtml, templates, users } from './fixtures.ts'

interface RenderBody {
  userId: string
  templateId: string
}

export const handlers = [
  http.get('/api/users', () => HttpResponse.json(users)),
  http.get('/api/templates', () => HttpResponse.json(templates)),
  http.post('/api/signatures/render', async ({ request }) => {
    const { userId, templateId } = (await request.json()) as RenderBody
    const user = users.find((candidate) => candidate.id === userId)
    const template = templates.find((candidate) => candidate.id === templateId)

    return user && template
      ? HttpResponse.json({ html: renderedSignatureHtml(user, template) })
      : problemResponse({ status: 404, title: 'Not found' })
  }),
]

export const server = setupServer(...handlers)

export const problemResponse = (problem: ProblemDetails & { status: number }) =>
  HttpResponse.json(problem, { status: problem.status, headers: { 'Content-Type': 'application/problem+json' } })
