import { Field } from './Field'

type TextFieldProps = {
  label: string
  value: string | null
  onChange: (value: string) => void
  error?: string
  hint?: string
  rows?: number
  type?: 'text' | 'url' | 'email' | 'date' | 'password'
  autoComplete?: string
  spellCheck?: boolean
}

export function TextField({ label, value, onChange, error, hint, rows, type = 'text', ...inputProps }: TextFieldProps) {
  return (
    <Field label={label} error={error} hint={hint}>
      {(control) =>
        rows ? (
          <textarea
            {...control}
            {...inputProps}
            rows={rows}
            value={value ?? ''}
            onChange={(e) => onChange(e.target.value)}
          />
        ) : (
          <input
            {...control}
            {...inputProps}
            type={type}
            value={value ?? ''}
            onChange={(e) => onChange(e.target.value)}
          />
        )
      }
    </Field>
  )
}
