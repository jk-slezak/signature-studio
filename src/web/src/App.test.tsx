import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { App } from './App.tsx'

describe('App', () => {
  it('renders the application title as the only top-level heading', () => {
    render(<App />)

    expect(screen.getByRole('heading', { level: 1, name: 'Signature Studio' })).toBeInTheDocument()
  })
})
