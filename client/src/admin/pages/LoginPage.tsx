import { Link } from 'react-router'
import { TextField } from '../../components/TextField'
import { DoorForm } from '../components/DoorForm'
import { useSignIn } from '../hooks/useSignIn'

export function LoginPage() {
  const { values, set, sending, bindText } = useSignIn('/api/session', { email: '', password: '', rememberMe: false })

  return (
    <DoorForm
      title="Sign in"
      submitLabel="Sign in"
      pendingLabel="Signing in…"
      isPending={sending.isPending}
      error={sending.error}
      onSubmit={() => sending.mutate()}
      footer={
        <p>
          <Link to="/">Back to the site</Link>
        </p>
      }
    >
      <TextField label="Email" type="email" autoComplete="username" {...bindText('email')} />
      <TextField label="Password" type="password" autoComplete="current-password" {...bindText('password')} />
      <label className="check">
        <input type="checkbox" checked={values.rememberMe} onChange={(e) => set({ rememberMe: e.target.checked })} />
        Keep me signed in on this computer
      </label>
    </DoorForm>
  )
}
