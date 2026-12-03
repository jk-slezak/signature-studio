import type { Template } from '../../api/types.ts'
import { ChoiceGroup } from '../../components/ChoiceGroup/ChoiceGroup.tsx'
import styles from './TemplatePicker.module.less'

interface TemplatePickerProps {
  templates: readonly Template[]
  selectedId: string | undefined
  onSelect: (id: string) => void
}

export function TemplatePicker({ templates, selectedId, onSelect }: TemplatePickerProps) {
  return (
    <div className={styles.picker}>
      <ChoiceGroup
        legend="Choose a template"
        name="template"
        options={templates}
        selectedId={selectedId}
        onSelect={onSelect}
        renderOption={(template) => (
          <span className={styles.text}>
            <span className={styles.name}>{template.name}</span>
            <span className={styles.description}>{template.description}</span>
          </span>
        )}
        emptyMessage="No templates are available."
      />
    </div>
  )
}
