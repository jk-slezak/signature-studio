import { useId } from 'react'
import { useRenderedSignature } from '../../api/queries.ts'
import type { User } from '../../api/types.ts'
import { QueryError } from '../../components/QueryError/QueryError.tsx'
import { CopyActions } from './CopyActions.tsx'
import { SignaturePreview } from './SignaturePreview.tsx'
import styles from './SignaturePanel.module.less'

interface SignaturePanelProps {
  user: User | undefined
  templateId: string | undefined
}

export function SignaturePanel({ user, templateId }: SignaturePanelProps) {
  const headingId = useId()
  const signature = useRenderedSignature(user?.id, templateId)
  const currentHtml = signature.isPlaceholderData ? undefined : signature.data?.html

  return (
    <section className={styles.panel} aria-labelledby={headingId}>
      <h2 id={headingId} className={styles.heading}>
        Preview
      </h2>
      {user && templateId ? (
        <SignaturePreview user={user} templateId={templateId} />
      ) : (
        <p className={styles.hint}>The preview appears once a person and a template are selected.</p>
      )}
      {signature.isError ? (
        <QueryError error={signature.error} onRetry={() => void signature.refetch()} />
      ) : (
        <CopyActions key={currentHtml} html={currentHtml} />
      )}
    </section>
  )
}
