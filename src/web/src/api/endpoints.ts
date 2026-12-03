import { postJson, requestJson } from './client.ts'
import type { RenderedSignature, Template, User } from './types.ts'

export const fetchUsers = (signal?: AbortSignal) => requestJson<User[]>('/api/users', { signal })

export const fetchTemplates = (signal?: AbortSignal) => requestJson<Template[]>('/api/templates', { signal })

export const renderSignature = (userId: string, templateId: string, signal?: AbortSignal) =>
  postJson<RenderedSignature>('/api/signatures/render', { userId, templateId }, { signal })
