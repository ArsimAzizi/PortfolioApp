import { TextField } from '../../components/TextField'
import { DoorForm } from '../components/DoorForm'
import { useSignIn } from '../hooks/useSignIn'

export function SetupPage() {
  const { sending, bindText } = useSignIn('/api/session/setup', { code: '', email: '', password: '' })

  return (
    <DoorForm
      title="Create the owner account"
      submitLabel="Create account"
      pendingLabel="Creating…"
      isPending={sending.isPending}
      error={sending.error}
      onSubmit={() => sending.mutate()}
    >
      <p>This site has no owner yet. There is only one account, and it can change everything on the site.</p>
      <TextField
        label="Setup code"
        hint="It is in the window where the server runs, after “This site has no owner yet”."
        autoComplete="off"
        spellCheck={false}
        {...bindText('code')}
      />
      <TextField label="Email" type="email" autoComplete="username" {...bindText('email')} />
      <TextField
        label="Password"
        hint="At least 12 characters. A short sentence works well."
        type="password"
        autoComplete="new-password"
        {...bindText('password')}
      />
    </DoorForm>
  )
}
