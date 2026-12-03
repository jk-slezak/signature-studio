import { useState } from 'react'
import { copyHtml, copySignature } from './clipboard.ts'
import styles from './CopyActions.module.less'

type CopyStatus = 'idle' | 'signatureCopied' | 'htmlCopied' | 'failed'

const STATUS_MESSAGES: Record<CopyStatus, string> = {
  idle: '',
  signatureCopied: "Signature copied. Paste it into your email client's signature settings.",
  htmlCopied: 'HTML copied.',
  failed: 'Copying failed. Your browser may block clipboard access.',
}

export function CopyActions({ html }: { html: string | undefined }) {
  const [status, setStatus] = useState<CopyStatus>('idle')

  async function copy(write: (html: string) => Promise<void>, successStatus: CopyStatus) {
    if (!html) {
      return
    }

    try {
      await write(html)
      setStatus(successStatus)
    } catch {
      setStatus('failed')
    }
  }

  return (
    <div className={styles.actions}>
      <div className={styles.buttons}>
        <button
          type="button"
          className={styles.primary}
          disabled={!html}
          onClick={() => void copy(copySignature, 'signatureCopied')}
        >
          Copy signature
        </button>
        <button
          type="button"
          className={styles.secondary}
          disabled={!html}
          onClick={() => void copy(copyHtml, 'htmlCopied')}
        >
          Copy HTML
        </button>
      </div>
      <p role="status" className={status === 'failed' ? styles.error : styles.status}>
        {STATUS_MESSAGES[status]}
      </p>
    </div>
  )
}
