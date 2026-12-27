import { useEffect, useRef } from 'react'
import { useBlocker } from 'react-router'

export function LeaveGuard({ when }: { when: boolean }) {
  const blocker = useBlocker(({ currentLocation, nextLocation }) => when && currentLocation.pathname !== nextLocation.pathname)
  const dialog = useRef<HTMLDialogElement>(null)

  useEffect(() => {
    if (!when) return
    const warn = (event: BeforeUnloadEvent) => event.preventDefault()
    window.addEventListener('beforeunload', warn)
    return () => window.removeEventListener('beforeunload', warn)
  }, [when])

  useEffect(() => {
    if (blocker.state === 'blocked') dialog.current?.showModal()
    else dialog.current?.close()
  }, [blocker.state])

  return (
    <dialog className="ask" ref={dialog} onCancel={() => blocker.reset?.()}>
      <h2>Leave without saving?</h2>
      <p>Your changes on this page will be lost.</p>
      <div className="actions">
        <button type="button" className="button button-ink" onClick={() => blocker.reset?.()}>
          Stay here
        </button>
        <button type="button" className="button button-plain" onClick={() => blocker.proceed?.()}>
          Leave
        </button>
      </div>
    </dialog>
  )
}
