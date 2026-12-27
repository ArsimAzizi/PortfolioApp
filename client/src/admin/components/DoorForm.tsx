import type { ReactNode } from 'react'
import { ErrorMessage } from '../../components/ErrorMessage'
import { Form } from '../../components/Form'
import { SubmitButton } from '../../components/SubmitButton'

type DoorFormProps = {
  title: string
  submitLabel: string
  pendingLabel: string
  isPending: boolean
  error: Error | null
  onSubmit: () => void
  children: ReactNode
  footer?: ReactNode
}

export function DoorForm({
  title,
  submitLabel,
  pendingLabel,
  isPending,
  error,
  onSubmit,
  children,
  footer,
}: DoorFormProps) {
  return (
    <main className="door">
      <Form error={error} onSubmit={onSubmit}>
        <h1>{title}</h1>
        {children}
        <ErrorMessage error={error} hideWhenOnFields />
        <SubmitButton label={submitLabel} pendingLabel={pendingLabel} isPending={isPending} />
        {footer}
      </Form>
    </main>
  )
}
