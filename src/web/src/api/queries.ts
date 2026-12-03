import { keepPreviousData, skipToken, useQuery } from '@tanstack/react-query'
import { fetchTemplates, fetchUsers, renderSignature } from './endpoints.ts'

export const queryKeys = {
  users: ['users'],
  templates: ['templates'],
  signature: (userId: string | undefined, templateId: string | undefined) => ['signature', userId, templateId],
} as const

export const useUsers = () =>
  useQuery({ queryKey: queryKeys.users, queryFn: ({ signal }) => fetchUsers(signal) })

export const useTemplates = () =>
  useQuery({ queryKey: queryKeys.templates, queryFn: ({ signal }) => fetchTemplates(signal) })

export const useRenderedSignature = (userId: string | undefined, templateId: string | undefined) =>
  useQuery({
    queryKey: queryKeys.signature(userId, templateId),
    queryFn:
      userId && templateId ? ({ signal }) => renderSignature(userId, templateId, signal) : skipToken,
    placeholderData: keepPreviousData,
  })
