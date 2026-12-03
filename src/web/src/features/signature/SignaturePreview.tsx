import type { User } from '../../api/types.ts'
import { useIsCustomElementDefined } from '../../hooks/useIsCustomElementDefined.ts'
import styles from './SignaturePreview.module.less'

const SIGNATURE_PREVIEW_TAG = 'signature-preview'

interface SignaturePreviewProps {
  user: User
  templateId: string
}

export function SignaturePreview({ user, templateId }: SignaturePreviewProps) {
  const isEngineReady = useIsCustomElementDefined(SIGNATURE_PREVIEW_TAG)

  return (
    <div className={styles.frame}>
      {!isEngineReady && (
        <p role="status" className={styles.loading}>
          Loading the preview engine…
        </p>
      )}
      <signature-preview
        template-id={templateId}
        user-id={user.id}
        display-name={user.displayName}
        job-title={user.jobTitle ?? undefined}
        department={user.department ?? undefined}
        mail={user.mail ?? undefined}
        phone={user.phone ?? undefined}
        photo-url={user.photoUrl}
      />
    </div>
  )
}
