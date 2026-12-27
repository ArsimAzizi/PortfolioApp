import { useMutation, type QueryKey } from '@tanstack/react-query'
import { useState } from 'react'
import { fieldErrors } from '../../api/client'
import { queryClient, refreshPublicPages } from '../../api/queries'

type TextKey<T> = { [K in keyof T]: T[K] extends string | null ? K : never }[keyof T] & string

type EditorOptions<Entity, Draft> = {
  initial: Draft
  toDraft: (entity: Entity) => Draft
  send: (draft: Draft) => Promise<Entity>
  keyOf: (entity: Entity) => QueryKey
  reloadKey?: QueryKey
  onSaved?: () => void
}

export function useEditor<Entity, Draft extends object>(options: EditorOptions<Entity, Draft>) {
  const { initial, toDraft, send, keyOf, reloadKey, onSaved } = options
  const [saved, setSaved] = useState(initial)
  const [draft, setDraft] = useState(initial)
  const isDirty = JSON.stringify(draft) !== JSON.stringify(saved)

  const set = (part: Partial<Draft>) => setDraft((old) => ({ ...old, ...part }))

  function replace(next: Draft) {
    setSaved(next)
    setDraft(next)
  }

  const save = useMutation({
    mutationFn: () => send(draft),
    onSuccess: (result) => {
      replace(toDraft(result))
      queryClient.setQueryData(keyOf(result), result)
      refreshPublicPages()
      onSaved?.()
    },
  })
  const errors = fieldErrors(save.error)

  async function reload() {
    if (!reloadKey) return
    save.reset()
    await queryClient.refetchQueries({ queryKey: reloadKey })
    const fresh = queryClient.getQueryData<Entity>(reloadKey)
    if (fresh) replace(toDraft(fresh))
  }

  const bindText = (name: TextKey<Draft>) => ({
    value: draft[name] as string | null,
    onChange: (value: string) => setDraft((old) => ({ ...old, [name]: value })),
    error: errors[name],
  })

  return { saved, draft, isDirty, errors, save, set, replace, reload, bindText }
}
