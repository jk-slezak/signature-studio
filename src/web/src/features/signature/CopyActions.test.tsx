import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { CopyActions } from './CopyActions.tsx'

const html = '<table role="presentation"><tr><td>Ada Nowak</td></tr></table>'

class FakeClipboardItem {
  readonly items: Record<string, Blob>

  constructor(items: Record<string, Blob>) {
    this.items = items
  }
}

function setUpClipboard(write = vi.fn().mockResolvedValue(undefined), writeText = vi.fn().mockResolvedValue(undefined)) {
  const user = userEvent.setup()
  vi.stubGlobal('ClipboardItem', FakeClipboardItem)
  Object.defineProperty(navigator, 'clipboard', { value: { write, writeText }, configurable: true })

  return { user, write, writeText }
}

afterEach(() => {
  vi.unstubAllGlobals()
})

describe('CopyActions', () => {
  it('copies the signature as rich HTML with a plain-text alternative', async () => {
    const { user, write } = setUpClipboard()
    render(<CopyActions html={html} />)

    await user.click(screen.getByRole('button', { name: 'Copy signature' }))

    const [[item]] = write.mock.calls[0] as [[FakeClipboardItem]]
    expect(Object.keys(item.items)).toEqual(['text/html', 'text/plain'])
    expect(await item.items['text/html'].text()).toBe(html)
    expect(await item.items['text/plain'].text()).toBe('Ada Nowak')
    expect(screen.getByRole('status')).toHaveTextContent('Signature copied.')
  })

  it('copies the HTML source as text', async () => {
    const { user, writeText } = setUpClipboard()
    render(<CopyActions html={html} />)

    await user.click(screen.getByRole('button', { name: 'Copy HTML' }))

    expect(writeText).toHaveBeenCalledWith(html)
    expect(screen.getByRole('status')).toHaveTextContent('HTML copied.')
  })

  it('reports when the browser blocks the clipboard', async () => {
    const { user } = setUpClipboard(vi.fn().mockRejectedValue(new DOMException('Denied', 'NotAllowedError')))
    render(<CopyActions html={html} />)

    await user.click(screen.getByRole('button', { name: 'Copy signature' }))

    expect(screen.getByRole('status')).toHaveTextContent('Copying failed.')
  })

  it('disables copying until there is a signature', () => {
    render(<CopyActions html={undefined} />)

    expect(screen.getByRole('button', { name: 'Copy signature' })).toBeDisabled()
    expect(screen.getByRole('button', { name: 'Copy HTML' })).toBeDisabled()
  })
})
