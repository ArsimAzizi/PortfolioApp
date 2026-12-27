import { useEffect, useRef, useState } from 'react'
import { SmallButton } from './SmallButton'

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
      <SmallButton tone="danger" disabled={disabled} onClick={() => setAsking(true)}>
        {label}
      </SmallButton>
    )
  }

  return (
    <span className="confirm" role="group" aria-label={question}>
      <span>{question}</span>
      <SmallButton tone="danger-solid" disabled={disabled} onClick={confirm}>
        {label}
      </SmallButton>
      <SmallButton ref={cancel} onClick={() => setAsking(false)}>
        Cancel
      </SmallButton>
    </span>
  )
}
