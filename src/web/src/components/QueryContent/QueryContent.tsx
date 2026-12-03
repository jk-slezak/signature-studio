import type { UseQueryResult } from '@tanstack/react-query'
import type { ReactNode } from 'react'
import { QueryError } from '../QueryError/QueryError.tsx'
import styles from './QueryContent.module.less'

interface QueryContentProps<T> {
  query: UseQueryResult<T>
  loadingLabel: string
  children: (data: T) => ReactNode
}

export function QueryContent<T>({ query, loadingLabel, children }: QueryContentProps<T>) {
  if (query.isError) {
    return <QueryError error={query.error} onRetry={() => void query.refetch()} />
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
