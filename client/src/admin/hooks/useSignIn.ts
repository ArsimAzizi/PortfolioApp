import { change, forgetToken } from '../../api/client'
import { queryClient, queryKeys } from '../../api/queries'
import { useForm } from '../../hooks/useForm'

export function useSignIn<Values extends object>(path: string, initial: Values) {
  return useForm({
    initial,
    send: (values) => change('POST', path, values),
    onSent: async () => {
      forgetToken()
      await queryClient.invalidateQueries({ queryKey: queryKeys.session })
    },
  })
}
