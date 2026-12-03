import { renderHook, waitFor } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { useIsCustomElementDefined } from './useIsCustomElementDefined.ts'

describe('useIsCustomElementDefined', () => {
  it('is true right away for an element that is already defined', () => {
    customElements.define('already-defined', class extends HTMLElement {})

    const { result } = renderHook(() => useIsCustomElementDefined('already-defined'))

    expect(result.current).toBe(true)
  })

  it('turns true once the element gets defined', async () => {
    const { result } = renderHook(() => useIsCustomElementDefined('defined-later'))
    expect(result.current).toBe(false)

    customElements.define('defined-later', class extends HTMLElement {})

    await waitFor(() => expect(result.current).toBe(true))
  })
})
