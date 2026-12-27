import { ApiError } from '../../api/client'
import { SubmitButton } from '../../components/SubmitButton'
import { SmallButton } from './SmallButton'

type SaveBarProps = {
  label: string
  isDirty: boolean
  save: { isPending: boolean; isSuccess: boolean; error: Error | null }
  onReload: () => void
}

export function SaveBar({ label, isDirty, save, onReload }: SaveBarProps) {
  const { error } = save
  const isConflict = error instanceof ApiError && error.status === 409

  return (
    <div className="save-bar">
      <SubmitButton label={label} pendingLabel="Saving…" isPending={save.isPending} />
      <p role="status" className={error ? 'save-problem' : undefined}>
        {statusText(isDirty, save)}
      </p>
      {isConflict && (
        <SmallButton onClick={onReload}>
          Reload and lose my changes
        </SmallButton>
      )}
    </div>
  )
}

function statusText(isDirty: boolean, { error, isSuccess }: SaveBarProps['save']) {
  if (error) return error.message
  if (isDirty) return 'You have changes that are not saved.'
  return isSuccess ? 'Saved.' : ''
}
