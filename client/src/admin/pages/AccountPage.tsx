import { useMutation } from '@tanstack/react-query'
import { useState } from 'react'
import { change, fieldErrors, forgetToken } from '../../api/client'
import { ErrorMessage } from '../../components/ErrorMessage'
import { Form } from '../../components/Form'
import { SubmitButton } from '../../components/SubmitButton'
import { TextField } from '../../components/TextField'
import { PageTitle } from '../components/PageTitle'

const emptyPasswords = { currentPassword: '', newPassword: '' }

export function AccountPage() {
  const [input, setInput] = useState(emptyPasswords)
  const save = useMutation({
    mutationFn: () => change('PUT', '/api/session/password', input),
    onSuccess: () => {
      forgetToken()
      setInput(emptyPasswords)
    },
  })
  const errors = fieldErrors(save.error)

  return (
    <>
      <PageTitle title="Account" />
      <Form className="panel" error={save.error} onSubmit={() => save.mutate()}>
        <h2>Change your password</h2>
        <p>Every other browser is signed out within a minute.</p>
        <TextField
          label="Current password"
          type="password"
          autoComplete="current-password"
          value={input.currentPassword}
          onChange={(currentPassword) => setInput({ ...input, currentPassword })}
          error={errors.currentPassword}
        />
        <TextField
          label="New password"
          hint="At least 12 characters."
          type="password"
          autoComplete="new-password"
          value={input.newPassword}
          onChange={(newPassword) => setInput({ ...input, newPassword })}
          error={errors.newPassword}
        />
        <ErrorMessage error={save.error} hideWhenOnFields />
        <SubmitButton label="Change password" pendingLabel="Saving…" isPending={save.isPending} />
        <p role="status">{save.isSuccess && 'Your password is changed.'}</p>
      </Form>
    </>
  )
}
