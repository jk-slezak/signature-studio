export async function copySignature(html: string) {
  await navigator.clipboard.write([
    new ClipboardItem({
      'text/html': new Blob([html], { type: 'text/html' }),
      'text/plain': new Blob([htmlToPlainText(html)], { type: 'text/plain' }),
    }),
  ])
}

export const copyHtml = (html: string) => navigator.clipboard.writeText(html)

export function htmlToPlainText(html: string) {
  const { body } = new DOMParser().parseFromString(html, 'text/html')

  return (body.textContent ?? '')
    .split('\n')
    .map((line) => line.trim())
    .filter(Boolean)
    .join('\n')
}
