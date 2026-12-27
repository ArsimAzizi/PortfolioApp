import { useEffect, useRef } from 'react'
import { change } from '../api/client'
import { useForm } from '../hooks/useForm'
import { ErrorMessage } from './ErrorMessage'
import { Form } from './Form'
import { SubmitButton } from './SubmitButton'
import { TextField } from './TextField'

const emptyMessage = { name: '', email: '', body: '', website: '' }

export function ContactForm() {
  const confirmation = useRef<HTMLDivElement>(null)
  const {
    values: message,
    set,
    sending,
    bindText,
  } = useForm({ initial: emptyMessage, send: (values) => change('POST', '/api/messages', values) })

  useEffect(() => {
    if (sending.isSuccess) confirmation.current?.focus()
  }, [sending.isSuccess])

  function writeAnother() {
    set({ body: '' })
    sending.reset()
  }

  if (sending.isSuccess) {
    return (
      <div className="contact-sent" ref={confirmation} tabIndex={-1}>
        <h3>Message sent</h3>
        <p>
          Thank you, {message.name}. I will answer to {message.email}.
        </p>
        <button className="button button-outline" type="button" onClick={writeAnother}>
          Write another message
        </button>
      </div>
    )
  }

  return (
    <Form className="contact-form" error={sending.error} onSubmit={() => sending.mutate()}>
      <TextField label="Your name" autoComplete="name" {...bindText('name')} />
      <TextField label="Your email" type="email" autoComplete="email" {...bindText('email')} />
      <TextField label="Message" rows={5} {...bindText('body')} />
      <div className="trap" aria-hidden="true">
        <label>
          Leave this empty
          <input
            tabIndex={-1}
            autoComplete="off"
            value={message.website}
            onChange={(e) => set({ website: e.target.value })}
          />
        </label>
      </div>
      <ErrorMessage error={sending.error} hideWhenOnFields />
      <SubmitButton tone="light" label="Send message" pendingLabel="Sending…" isPending={sending.isPending} />
    </Form>
  )
}
