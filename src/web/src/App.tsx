import styles from './App.module.less'

export function App() {
  return (
    <div className={styles.layout}>
      <header className={styles.header}>
        <div className={styles.headerInner}>
          <h1 className={styles.title}>Signature Studio</h1>
          <p className={styles.tagline}>
            Generate email-client-safe HTML signatures from your organization&apos;s directory.
          </p>
        </div>
      </header>
      <main className={styles.main}>
        <p className={styles.placeholder}>Directory, templates and live preview are coming next.</p>
      </main>
    </div>
  )
}
