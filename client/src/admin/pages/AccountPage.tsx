import { change, forgetToken } from '../../api/client'
import { ErrorMessage } from '../../components/ErrorMessage'
import { Form } from '../../components/Form'
import { SubmitButton } from '../../components/SubmitButton'
import { TextField } from '../../components/TextField'
import { useForm } from '../../hooks/useForm'
import { PageTitle } from '../components/PageTitle'

export function AccountPage() {
  const { sending, bindText } = useForm({
    initial: { currentPassword: '', newPassword: '' },
    send: (passwords) => change('PUT', '/api/session/password', passwords),
    onSent: forgetToken,
    clearWhenSent: true,
  })

  return (
    <>
      <PageTitle title="Account" />
      <Form className="panel panel-narrow" error={sending.error} onSubmit={() => sending.mutate()}>
        <h2>Change your password</h2>
        <p>Every other browser is signed out within a minute.</p>
        <TextField
          label="Current password"
          type="password"
          autoComplete="current-password"
          {...bindText('currentPassword')}
        />
        <TextField
          label="New password"
          hint="At least 12 characters."
          type="password"
          autoComplete="new-password"
          {...bindText('newPassword')}
        />
        <ErrorMessage error={sending.error} hideWhenOnFields />
        <SubmitButton label="Change password" pendingLabel="Saving…" isPending={sending.isPending} />
        <p role="status">{sending.isSuccess && 'Your password is changed.'}</p>
      </Form>
    </>
  )
}
