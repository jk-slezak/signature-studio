import { describe, expect, it } from 'vitest'
import { toPreviewDocument } from './previewDocument.ts'

describe('toPreviewDocument', () => {
  it('wraps the signature in a standards-mode document', () => {
    const document = toPreviewDocument('<table role="presentation"></table>')

    expect(document).toMatch(/^<!doctype html>/)
    expect(document).toContain('<meta charset="utf-8">')
    expect(document).toContain('<table role="presentation"></table>')
  })
})
