import { hasFieldErrors } from '../api/client'

type ErrorMessageProps = { error: Error | null | undefined; hideWhenOnFields?: boolean }

export function ErrorMessage({ error, hideWhenOnFields = false }: ErrorMessageProps) {
  if (!error || (hideWhenOnFields && hasFieldErrors(error))) return null
  return (
    <p className="form-error" role="alert">
      {error.message}
    </p>
  )
}
