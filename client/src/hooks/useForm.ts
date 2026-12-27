import { useMutation } from '@tanstack/react-query'
import { useState } from 'react'
import { fieldErrors } from '../api/client'
import { createTextBinder } from '../lib/bindText'

type FormOptions<Values> = {
  initial: Values
  send: (values: Values) => Promise<unknown>
  onSent?: () => unknown
  clearWhenSent?: boolean
}

export function useForm<Values extends object>({ initial, send, onSent, clearWhenSent = false }: FormOptions<Values>) {
  const [values, setValues] = useState(initial)
  const set = (part: Partial<Values>) => setValues((old) => ({ ...old, ...part }))

  const sending = useMutation({
    mutationFn: () => send(values),
    onSuccess: async () => {
      if (clearWhenSent) setValues(initial)
      await onSent?.()
    },
  })

  return { values, set, sending, bindText: createTextBinder(values, fieldErrors(sending.error), set) }
}
