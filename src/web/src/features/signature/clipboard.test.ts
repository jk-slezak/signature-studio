import { describe, expect, it } from 'vitest'
import { htmlToPlainText } from './clipboard.ts'

describe('htmlToPlainText', () => {
  it('keeps one line per block of the signature and drops markup and blank lines', () => {
    const html = `
      <table role="presentation">
        <tr>
          <td>
            <p><strong>Ada Nowak</strong></p>
            <p>Frontend Developer &middot; Engineering</p>
            <p><a href="mailto:ada@example.com">ada@example.com</a></p>
          </td>
        </tr>
      </table>`

    expect(htmlToPlainText(html)).toBe('Ada Nowak\nFrontend Developer · Engineering\nada@example.com')
  })
})
