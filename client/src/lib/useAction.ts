import { useCallback, useRef, useState } from 'react'
import { useToast } from '../components/ui/Toast'

/** Runs an async action with loading lock + success/error toast. Prevents double-clicks. */
export function useAction() {
  const toast = useToast()
  const [loading, setLoading] = useState(false)
  const lock = useRef(false)

  const run = useCallback(async (action: () => Promise<void>, successMessage: string) => {
    if (lock.current) return
    lock.current = true
    setLoading(true)
    try {
      await action()
      toast.success(successMessage)
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'حدث خطأ')
    } finally {
      lock.current = false
      setLoading(false)
    }
  }, [toast])

  return { loading, run }
}
