import { useMutation } from '@tanstack/react-query'
import { useState } from 'react'
import { change, fieldErrors } from '../../api/client'
import { queryClient, queryKeys, refreshPublicPages } from '../../api/queries'
import type { Profile } from '../../api/types'
import { ErrorMessage } from '../../components/ErrorMessage'
import { fileForm } from '../../lib/fileForm'
import { ConfirmButton } from './ConfirmButton'
import { FileField } from './FileField'

const cvUrl = '/api/admin/profile/cv'

export function CvEditor({ hasCv }: { hasCv: boolean }) {
  const [file, setFile] = useState<File | null>(null)

  function finish(nowHasCv: boolean) {
    queryClient.setQueryData<Profile>(queryKeys.profile, (old) => old && { ...old, hasCv: nowHasCv })
    refreshPublicPages()
    setFile(null)
  }

  const upload = useMutation({
    mutationFn: () => change('PUT', cvUrl, fileForm(file)),
    onSuccess: () => finish(true),
  })
  const remove = useMutation({ mutationFn: () => change('DELETE', cvUrl), onSuccess: () => finish(false) })
  const isBusy = upload.isPending || remove.isPending

  return (
    <section className="panel">
      <h2>PDF</h2>
      <p>
        {hasCv ? (
          <>
            Visitors can download <a href="/cv">this file</a>. A new file replaces it.
          </>
        ) : (
          'There is no file, so the download links are hidden.'
        )}
      </p>
      <FileField
        label="New file"
        hint="PDF, up to 10 MB."
        accept="application/pdf"
        file={file}
        onChange={setFile}
        error={fieldErrors(upload.error).file ?? upload.error?.message}
      />
      <ErrorMessage error={remove.error} />
      <div className="row-buttons">
        <button type="button" className="button button-ink" disabled={!file || isBusy} onClick={() => upload.mutate()}>
          {upload.isPending ? 'Uploading…' : 'Upload PDF'}
        </button>
        {hasCv && (
          <ConfirmButton
            label="Remove PDF"
            question="Remove the PDF from the site?"
            disabled={isBusy}
            onConfirm={() => remove.mutate()}
          />
        )}
      </div>
    </section>
  )
}
