import { useMutation } from '@tanstack/react-query'
import { useState, type ReactNode } from 'react'
import { change, fieldErrors } from '../../api/client'
import { queryClient, queryKeys, refresh, refreshPublicPages } from '../../api/queries'
import type { EditableProject, Picture } from '../../api/types'
import { ErrorMessage } from '../../components/ErrorMessage'
import { Form } from '../../components/Form'
import { SubmitButton } from '../../components/SubmitButton'
import { TextField } from '../../components/TextField'
import { fileForm } from '../../lib/fileForm'
import { moveItem } from '../../lib/moveItem'
import { ConfirmButton } from './ConfirmButton'
import { FileField } from './FileField'
import { MoveButtons } from './MoveButtons'

type PictureChange = { method: 'PUT' | 'DELETE'; path: string; body?: unknown }

export function PictureEditor({ projectId, pictures }: { projectId: number; pictures: Picture[] }) {
  const baseUrl = `/api/admin/projects/${projectId}/images`

  function showPictures(images: Picture[]) {
    queryClient.setQueryData<EditableProject>(queryKeys.editableProject(projectId), (old) => old && { ...old, images })
    refresh(queryKeys.projectRows)
    refreshPublicPages()
  }

  const update = useMutation({
    mutationFn: ({ method, path, body }: PictureChange) => change<Picture[]>(method, baseUrl + path, body),
    onSuccess: showPictures,
  })

  function move(from: number, to: number) {
    const ids = moveItem(pictures, from, to).map((picture) => picture.id)
    update.mutate({ method: 'PUT', path: '/order', body: { ids } })
  }

  return (
    <section className="panel" aria-labelledby="pictures-title">
      <h2 id="pictures-title">Pictures</h2>
      <p>The first wide picture is the cover. Changes here are saved right away.</p>
      <ErrorMessage error={update.error} />
      <ol className="pictures">
        {pictures.map((picture, index) => (
          <PictureRow
            key={picture.id}
            picture={picture}
            isSaving={update.isPending}
            onDescribe={(altText) => update.mutate({ method: 'PUT', path: `/${picture.id}`, body: { altText } })}
          >
            <MoveButtons
              name={`picture ${index + 1}`}
              index={index}
              count={pictures.length}
              disabled={update.isPending}
              onMove={move}
            >
              <ConfirmButton
                label="Delete"
                question="Delete this picture?"
                disabled={update.isPending}
                onConfirm={() => update.mutate({ method: 'DELETE', path: `/${picture.id}` })}
              />
            </MoveButtons>
          </PictureRow>
        ))}
      </ol>
      <AddPicture url={baseUrl} onAdded={showPictures} />
    </section>
  )
}

type PictureRowProps = {
  picture: Picture
  isSaving: boolean
  onDescribe: (altText: string) => void
  children: ReactNode
}

function PictureRow({ picture, isSaving, onDescribe, children }: PictureRowProps) {
  const [altText, setAltText] = useState(picture.altText)
  const trimmed = altText.trim()
  const isChanged = trimmed !== '' && trimmed !== picture.altText

  return (
    <li>
      <img src={picture.url} alt="" loading="lazy" />
      <div>
        <TextField label="What it shows" value={altText} onChange={setAltText} />
        <div className="row-buttons">
          {isChanged && (
            <button
              type="button"
              className="small-button small-button-strong"
              disabled={isSaving}
              onClick={() => onDescribe(altText)}
            >
              Save description
            </button>
          )}
          {children}
        </div>
      </div>
    </li>
  )
}

function AddPicture({ url, onAdded }: { url: string; onAdded: (pictures: Picture[]) => void }) {
  const [file, setFile] = useState<File | null>(null)
  const [altText, setAltText] = useState('')
  const add = useMutation({
    mutationFn: () => change<Picture[]>('POST', url, fileForm(file, { altText })),
    onSuccess: (pictures) => {
      onAdded(pictures)
      setFile(null)
      setAltText('')
    },
  })
  const errors = fieldErrors(add.error)

  return (
    <Form className="add-picture" error={add.error} onSubmit={() => add.mutate()}>
      <h3>Add a picture</h3>
      <FileField
        label="File"
        hint="JPEG, PNG or WebP, up to 5 MB."
        accept="image/jpeg,image/png,image/webp"
        file={file}
        onChange={setFile}
        error={errors.file}
      />
      <TextField
        label="What it shows"
        hint="For people who cannot see it, for example “Kitchen board with three orders”."
        value={altText}
        onChange={setAltText}
        error={errors.altText}
      />
      <ErrorMessage error={add.error} hideWhenOnFields />
      <SubmitButton label="Add picture" pendingLabel="Uploading…" isPending={add.isPending} disabled={!file} />
    </Form>
  )
}
