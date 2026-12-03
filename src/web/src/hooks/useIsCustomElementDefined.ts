import { useEffect, useState } from 'react'

export function useIsCustomElementDefined(tagName: string) {
  const [isDefined, setIsDefined] = useState(() => customElements.get(tagName) !== undefined)

  useEffect(() => {
    if (isDefined) {
      return
    }

    let isSubscribed = true
    void customElements.whenDefined(tagName).then(() => {
      if (isSubscribed) {
        setIsDefined(true)
      }
    })

    return () => {
      isSubscribed = false
    }
  }, [tagName, isDefined])

  return isDefined
}
