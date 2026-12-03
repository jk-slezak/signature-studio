import { QueryClientProvider } from '@tanstack/react-query'
import { render } from '@testing-library/react'
import type { ReactElement } from 'react'
import { createQueryClient } from '../api/queryClient.ts'

export function renderWithClient(ui: ReactElement) {
  const client = createQueryClient({ retry: false })

  return render(<QueryClientProvider client={client}>{ui}</QueryClientProvider>)
}
