import { useEffect, useRef, type FormEvent, type ReactNode } from 'react'

type FormProps = { className?: string; error: Error | null; onSubmit: () => void; children: ReactNode }

export function Form({ className, error, onSubmit, children }: FormProps) {
  const form = useRef<HTMLFormElement>(null)

  useEffect(() => {
    if (error) form.current?.querySelector<HTMLElement>('[aria-invalid="true"]')?.focus()
  }, [error])

  function submit(event: FormEvent) {
    event.preventDefault()
    onSubmit()
  }

  return (
    <form className={className} ref={form} onSubmit={submit} noValidate>
      {children}
    </form>
  )
}
