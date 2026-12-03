import styles from './QueryError.module.less'

interface QueryErrorProps {
  error: unknown
  onRetry: () => void
}

const FALLBACK_ERROR_MESSAGE = 'Something went wrong.'

export function QueryError({ error, onRetry }: QueryErrorProps) {
  return (
    <div role="alert" className={styles.error}>
      <p>{error instanceof Error ? error.message : FALLBACK_ERROR_MESSAGE}</p>
      <button type="button" className={styles.retry} onClick={onRetry}>
        Try again
      </button>
    </div>
  )
}
