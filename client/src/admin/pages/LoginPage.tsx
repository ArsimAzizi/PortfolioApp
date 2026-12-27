import { useState } from 'react'
import { Link } from 'react-router'
import { fieldErrors } from '../../api/client'
import { TextField } from '../../components/TextField'
import { DoorForm } from '../components/DoorForm'
import { useSignIn } from '../hooks/useSignIn'

export function LoginPage() {
  const [input, setInput] = useState({ email: '', password: '', rememberMe: false })
  const signIn = useSignIn('/api/session', input)
  const errors = fieldErrors(signIn.error)

  return (
    <DoorForm
      title="Sign in"
      submitLabel="Sign in"
      isPending={signIn.isPending}
      error={signIn.error}
      onSubmit={() => signIn.mutate()}
      footer={
        <p>
          <Link to="/">Back to the site</Link>
        </p>
      }
    >
      <TextField
        label="Email"
        type="email"
        autoComplete="username"
        value={input.email}
        onChange={(email) => setInput({ ...input, email })}
        error={errors.email}
      />
      <TextField
        label="Password"
        type="password"
        autoComplete="current-password"
        value={input.password}
        onChange={(password) => setInput({ ...input, password })}
        error={errors.password}
      />
      <label className="check">
        <input
          type="checkbox"
          checked={input.rememberMe}
          onChange={(e) => setInput({ ...input, rememberMe: e.target.checked })}
        />
        Keep me signed in on this computer
      </label>
    </DoorForm>
  )
}
