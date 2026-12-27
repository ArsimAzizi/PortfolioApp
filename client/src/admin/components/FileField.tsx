import { useEffect, useRef } from 'react'
import { Field } from '../../components/Field'

type FileFieldProps = {
  label: string
  hint: string
  accept: string
  file: File | null
  onChange: (file: File | null) => void
  error?: string
}

export function FileField({ label, hint, accept, file, onChange, error }: FileFieldProps) {
  const input = useRef<HTMLInputElement>(null)

  useEffect(() => {
    if (!file && input.current) input.current.value = ''
  }, [file])

  return (
    <Field label={label} hint={hint} error={error}>
      {(control) => (
        <input
          {...control}
          ref={input}
          type="file"
          accept={accept}
          onChange={(e) => onChange(e.target.files?.[0] ?? null)}
        />
      )}
    </Field>
  )
}
