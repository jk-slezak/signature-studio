import { act, renderHook } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { useSelectedId } from './useSelectedId.ts'

const items = [{ id: 'a' }, { id: 'b' }]

describe('useSelectedId', () => {
  it('selects nothing until items exist', () => {
    const { result } = renderHook(() => useSelectedId(undefined))

    expect(result.current[0]).toBeUndefined()
  })

  it('defaults to the first item, then follows the chosen one', () => {
    const { result } = renderHook(() => useSelectedId(items))
    expect(result.current[0]).toBe('a')

    act(() => result.current[1]('b'))

    expect(result.current[0]).toBe('b')
  })

  it('falls back to the first item when the chosen one disappears', () => {
    const { result, rerender } = renderHook(({ list }) => useSelectedId(list), { initialProps: { list: items } })
    act(() => result.current[1]('b'))

    rerender({ list: [{ id: 'a' }] })

    expect(result.current[0]).toBe('a')
  })
})
