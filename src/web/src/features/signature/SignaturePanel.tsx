import { useId } from 'react'
import { useRenderedSignature } from '../../api/queries.ts'
import { QueryContent } from '../../components/QueryContent/QueryContent.tsx'
import { CopyActions } from './CopyActions.tsx'
import { SignaturePreview } from './SignaturePreview.tsx'
import styles from './SignaturePanel.module.less'

interface SignaturePanelProps {
  userId: string | undefined
  templateId: string | undefined
}

export function SignaturePanel({ userId, templateId }: SignaturePanelProps) {
  const headingId = useId()
  const signature = useRenderedSignature(userId, templateId)
  const currentHtml = signature.isPlaceholderData ? undefined : signature.data?.html

  return (
    <section className={styles.panel} aria-labelledby={headingId}>
      <h2 id={headingId} className={styles.heading}>
        Preview
      </h2>
      <QueryContent
        query={signature}
        loadingLabel={userId && templateId ? 'Rendering signature…' : 'The preview appears once a person and a template are selected.'}
      >
        {({ html }) => <SignaturePreview html={html} isUpdating={signature.isPlaceholderData} />}
      </QueryContent>
      <CopyActions key={currentHtml} html={currentHtml} />
    </section>
  )
}
