type SubmitButtonProps = {
  label: string
  pendingLabel?: string
  isPending: boolean
  disabled?: boolean
  tone?: 'ink' | 'light'
}

export function SubmitButton({ label, pendingLabel = label, isPending, disabled = false, tone = 'ink' }: SubmitButtonProps) {
  return (
    <button className={`button button-${tone}`} type="submit" disabled={disabled || isPending}>
      {isPending ? pendingLabel : label}
    </button>
  )
}
