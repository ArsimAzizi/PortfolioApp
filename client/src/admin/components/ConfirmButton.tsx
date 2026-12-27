import { useEffect, useRef, useState } from 'react'

type ConfirmButtonProps = { label: string; question: string; onConfirm: () => void; disabled?: boolean }

export function ConfirmButton({ label, question, onConfirm, disabled = false }: ConfirmButtonProps) {
  const [asking, setAsking] = useState(false)
  const cancel = useRef<HTMLButtonElement>(null)

  useEffect(() => {
    if (asking) cancel.current?.focus()
  }, [asking])

  function confirm() {
    setAsking(false)
    onConfirm()
  }

  if (!asking) {
    return (
      <button type="button" className="small-button danger" disabled={disabled} onClick={() => setAsking(true)}>
        {label}
      </button>
    )
  }

  return (
    <span className="confirm" role="group" aria-label={question}>
      <span>{question}</span>
      <button type="button" className="small-button danger-solid" disabled={disabled} onClick={confirm}>
        {label}
      </button>
      <button type="button" className="small-button" ref={cancel} onClick={() => setAsking(false)}>
        Cancel
      </button>
    </span>
  )
}
