import { QueryClient, type DefaultOptions } from '@tanstack/react-query'

const FIVE_MINUTES = 5 * 60 * 1000

export function createQueryClient(overrides?: DefaultOptions['queries']) {
  return new QueryClient({
    defaultOptions: {
      queries: {
        staleTime: FIVE_MINUTES,
        retry: 1,
        refetchOnWindowFocus: false,
        ...overrides,
      },
    },
  })
}
