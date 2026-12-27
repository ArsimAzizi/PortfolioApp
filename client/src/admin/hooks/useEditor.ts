import { useMutation, type QueryKey } from '@tanstack/react-query'
import { useState } from 'react'
import { fieldErrors } from '../../api/client'
import { queryClient, refreshPublicPages } from '../../api/queries'
import { createTextBinder } from '../../lib/bindText'

type EditorOptions<Entity, Draft> = {
  initial: Draft
  toDraft: (entity: Entity) => Draft
  send: (draft: Draft) => Promise<Entity>
  keyOf: (entity: Entity) => QueryKey
  reloadKey?: QueryKey
  onSaved?: () => void
  closesWhenSaved?: boolean
}

export function useEditor<Entity, Draft extends { version: string }>(options: EditorOptions<Entity, Draft>) {
  const { initial, toDraft, send, keyOf, reloadKey, onSaved, closesWhenSaved = false } = options
  const [saved, setSaved] = useState(initial)
  const [draft, setDraft] = useState(initial)
  const isDirty = JSON.stringify(draft) !== JSON.stringify(saved)

  const set = (part: Partial<Draft>) => setDraft((old) => ({ ...old, ...part }))

  function replace(next: Draft) {
    setSaved(next)
    setDraft(next)
  }

  const save = useMutation({
    mutationFn: (sent: Draft) => send(sent),
    onSuccess: (result, sent) => {
      const next = toDraft(result)
      setSaved(next)
      setDraft((current) => (current === sent || closesWhenSaved ? next : { ...current, version: next.version }))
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

  return { saved, draft, isDirty, errors, save, set, replace, reload, bindText: createTextBinder(draft, errors, set) }
}
