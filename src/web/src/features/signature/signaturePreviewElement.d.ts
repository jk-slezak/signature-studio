import type { DetailedHTMLProps, HTMLAttributes } from 'react'

interface SignaturePreviewAttributes {
  'template-id'?: string
  'user-id'?: string
  'display-name'?: string
  'job-title'?: string
  department?: string
  mail?: string
  phone?: string
  'photo-url'?: string
}

declare module 'react' {
  namespace JSX {
    interface IntrinsicElements {
      'signature-preview': DetailedHTMLProps<HTMLAttributes<HTMLElement>, HTMLElement> & SignaturePreviewAttributes
    }
  }
}
