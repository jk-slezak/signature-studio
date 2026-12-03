import { useState } from 'react'

export function useSelectedId(items: readonly { id: string }[] | undefined) {
  const [chosenId, setChosenId] = useState<string>()

  const selectedId = items?.some((item) => item.id === chosenId) ? chosenId : items?.[0]?.id

  return [selectedId, setChosenId] as const
}
