import { render, screen, waitFor } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { users } from '../../test/fixtures.ts'
import { SignaturePreview } from './SignaturePreview.tsx'

describe('SignaturePreview', () => {
  it('drops the loading message once the Blazor element is defined', async () => {
    render(<SignaturePreview user={users[0]} templateId="classic" />)
    expect(screen.getByRole('status')).toHaveTextContent('Loading the preview engine…')

    customElements.define('signature-preview', class extends HTMLElement {})

    await waitFor(() => expect(screen.queryByRole('status')).not.toBeInTheDocument())
  })
})
