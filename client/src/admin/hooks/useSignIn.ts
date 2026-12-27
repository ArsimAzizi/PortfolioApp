import { useMutation } from '@tanstack/react-query'
import { change, forgetToken } from '../../api/client'
import { queryClient, queryKeys } from '../../api/queries'

export function useSignIn(path: string, input: object) {
  return useMutation({
    mutationFn: () => change('POST', path, input),
    onSuccess: async () => {
      forgetToken()
      await queryClient.invalidateQueries({ queryKey: queryKeys.session })
    },
  })
}
