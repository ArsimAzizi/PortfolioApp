import { useState } from 'react'
import { fieldErrors } from '../../api/client'
import { TextField } from '../../components/TextField'
import { DoorForm } from '../components/DoorForm'
import { useSignIn } from '../hooks/useSignIn'

export function SetupPage() {
  const [input, setInput] = useState({ code: '', email: '', password: '' })
  const create = useSignIn('/api/session/setup', input)
  const errors = fieldErrors(create.error)

  return (
    <DoorForm
      title="Create the owner account"
      submitLabel="Create account"
      isPending={create.isPending}
      error={create.error}
      onSubmit={() => create.mutate()}
    >
      <p>This site has no owner yet. There is only one account, and it can change everything on the site.</p>
      <TextField
        label="Setup code"
        hint="It is in the window where the server runs, after “This site has no owner yet”."
        autoComplete="off"
        spellCheck={false}
        value={input.code}
        onChange={(code) => setInput({ ...input, code })}
        error={errors.code}
      />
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
        hint="At least 12 characters. A short sentence works well."
        type="password"
        autoComplete="new-password"
        value={input.password}
        onChange={(password) => setInput({ ...input, password })}
        error={errors.password}
      />
    </DoorForm>
  )
}
