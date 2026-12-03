import type { ReactNode } from 'react'
import styles from './ChoiceGroup.module.less'

interface ChoiceGroupProps<T extends { id: string }> {
  legend: string
  name: string
  options: readonly T[]
  selectedId: string | undefined
  onSelect: (id: string) => void
  renderOption: (option: T) => ReactNode
  emptyMessage: string
}

export function ChoiceGroup<T extends { id: string }>({
  legend,
  name,
  options,
  selectedId,
  onSelect,
  renderOption,
  emptyMessage,
}: ChoiceGroupProps<T>) {
  return (
    <fieldset className={styles.group}>
      <legend className={styles.legend}>
        <h2 className={styles.heading}>{legend}</h2>
      </legend>
      {options.length === 0 ? (
        <p className={styles.empty}>{emptyMessage}</p>
      ) : (
        <div className={styles.options}>
          {options.map((option) => (
            <label key={option.id} className={styles.option}>
              <input
                className={styles.input}
                type="radio"
                name={name}
                value={option.id}
                checked={option.id === selectedId}
                onChange={() => onSelect(option.id)}
              />
              {renderOption(option)}
            </label>
          ))}
        </div>
      )}
    </fieldset>
  )
}
