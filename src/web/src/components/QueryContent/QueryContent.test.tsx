import { useQuery } from '@tanstack/react-query'
import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { ApiError } from '../../api/client.ts'
import { renderWithClient } from '../../test/renderWithClient.tsx'
import { QueryContent } from './QueryContent.tsx'

function Greeting({ load }: { load: () => Promise<string> }) {
  const query = useQuery({ queryKey: ['greeting'], queryFn: load })

  return (
    <QueryContent query={query} loadingLabel="Loading greeting…">
      {(greeting) => <p>{greeting}</p>}
    </QueryContent>
  )
}

describe('QueryContent', () => {
  it('announces loading, then renders the data', async () => {
    renderWithClient(<Greeting load={() => Promise.resolve('Hello')} />)

    expect(screen.getByRole('status')).toHaveTextContent('Loading greeting…')
    expect(await screen.findByText('Hello')).toBeInTheDocument()
  })

  it('shows the error message and retries on request', async () => {
    const load = vi
      .fn<() => Promise<string>>()
      .mockRejectedValueOnce(new ApiError(503, 'Service Unavailable', { detail: 'Directory is offline.' }))
      .mockResolvedValueOnce('Hello again')
    renderWithClient(<Greeting load={load} />)

    expect(await screen.findByRole('alert')).toHaveTextContent('Directory is offline.')

    await userEvent.click(screen.getByRole('button', { name: 'Try again' }))

    expect(await screen.findByText('Hello again')).toBeInTheDocument()
  })
})
