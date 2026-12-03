import type { UseQueryResult } from '@tanstack/react-query'
import type { ReactNode } from 'react'
import styles from './QueryContent.module.less'

interface QueryContentProps<T> {
  query: UseQueryResult<T>
  loadingLabel: string
  children: (data: T) => ReactNode
}

const FALLBACK_ERROR_MESSAGE = 'Something went wrong.'

export function QueryContent<T>({ query, loadingLabel, children }: QueryContentProps<T>) {
  if (query.isError) {
    return (
      <div role="alert" className={styles.error}>
        <p>{query.error instanceof Error ? query.error.message : FALLBACK_ERROR_MESSAGE}</p>
        <button type="button" className={styles.retry} onClick={() => void query.refetch()}>
          Try again
        </button>
      </div>
    )
  }

  if (query.data === undefined) {
    return (
      <p role="status" className={styles.loading}>
        {loadingLabel}
      </p>
    )
  }

  return children(query.data)
}
