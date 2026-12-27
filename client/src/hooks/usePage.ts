import { useEffect } from 'react'

let lastCounted = ''

export function usePage(title: string | undefined, path?: string) {
  useEffect(() => {
    if (title) document.title = title
  }, [title])

  useEffect(() => {
    if (!path || path === lastCounted) return
    lastCounted = path
    void fetch('/api/views', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ path }),
      keepalive: true,
    }).catch(() => undefined)
  }, [path])
}
