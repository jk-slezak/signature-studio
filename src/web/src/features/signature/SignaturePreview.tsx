import { toPreviewDocument } from './previewDocument.ts'
import styles from './SignaturePreview.module.less'

interface SignaturePreviewProps {
  html: string
  isUpdating: boolean
}

export function SignaturePreview({ html, isUpdating }: SignaturePreviewProps) {
  return (
    <div className={styles.frame} aria-busy={isUpdating}>
      <iframe className={styles.iframe} title="Signature preview" sandbox="" srcDoc={toPreviewDocument(html)} />
    </div>
  )
}
