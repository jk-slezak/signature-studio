import styles from './App.module.less'
import { useTemplates, useUsers } from './api/queries.ts'
import { QueryContent } from './components/QueryContent/QueryContent.tsx'
import { SkipLink } from './components/SkipLink/SkipLink.tsx'
import { UserPicker } from './features/directory/UserPicker.tsx'
import { SignaturePanel } from './features/signature/SignaturePanel.tsx'
import { TemplatePicker } from './features/templates/TemplatePicker.tsx'
import { useSelectedId } from './hooks/useSelectedId.ts'

const MAIN_ID = 'main'

export function App() {
  const users = useUsers()
  const templates = useTemplates()
  const [userId, selectUser] = useSelectedId(users.data)
  const [templateId, selectTemplate] = useSelectedId(templates.data)
  const selectedUser = users.data?.find((user) => user.id === userId)

  return (
    <div className={styles.layout}>
      <SkipLink targetId={MAIN_ID} />
      <header className={styles.header}>
        <div className={styles.headerInner}>
          <h1 className={styles.title}>Signature Studio</h1>
          <p className={styles.tagline}>
            Generate email-client-safe HTML signatures from your organization&apos;s directory.
          </p>
        </div>
      </header>
      <main id={MAIN_ID} tabIndex={-1} className={styles.main}>
        <div className={styles.people}>
          <QueryContent query={users} loadingLabel="Loading people…">
            {(list) => <UserPicker users={list} selectedId={userId} onSelect={selectUser} />}
          </QueryContent>
        </div>
        <div className={styles.workspace}>
          <QueryContent query={templates} loadingLabel="Loading templates…">
            {(list) => <TemplatePicker templates={list} selectedId={templateId} onSelect={selectTemplate} />}
          </QueryContent>
          <SignaturePanel user={selectedUser} templateId={templateId} />
        </div>
      </main>
    </div>
  )
}
