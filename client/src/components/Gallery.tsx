import { useRef, useState, type KeyboardEvent, type MouseEvent } from 'react'
import type { Picture } from '../api/types'
import { Shot } from './Shot'

export function Gallery({ pictures }: { pictures: Picture[] }) {
  const dialog = useRef<HTMLDialogElement>(null)
  const closeButton = useRef<HTMLButtonElement>(null)
  const [openIndex, setOpenIndex] = useState<number | null>(null)
  const open = openIndex === null ? undefined : pictures[openIndex]
  const hasSeveral = pictures.length > 1

  function show(index: number) {
    setOpenIndex(index)
    dialog.current?.showModal()
    closeButton.current?.focus()
  }

  function step(offset: number) {
    setOpenIndex((index) => (index === null ? null : (index + offset + pictures.length) % pictures.length))
  }

  function stepOnClick(event: MouseEvent, offset: number) {
    event.stopPropagation()
    step(offset)
  }

  function stepOnArrow(event: KeyboardEvent) {
    if (event.key === 'ArrowLeft') step(-1)
    if (event.key === 'ArrowRight') step(1)
  }

  return (
    <>
      <ul className="gallery">
        {pictures.map((picture, index) => (
          <li key={picture.id}>
            <button type="button" aria-label={`Enlarge: ${picture.altText}`} onClick={() => show(index)}>
              <Shot picture={picture} />
            </button>
            <p>{picture.altText}</p>
          </li>
        ))}
      </ul>
      <dialog
        className="viewer"
        ref={dialog}
        aria-label={open?.altText}
        onClick={() => dialog.current?.close()}
        onClose={() => setOpenIndex(null)}
        onKeyDown={stepOnArrow}
      >
        {open && <img key={open.id} src={open.url} alt="" width={open.width} height={open.height} />}
        <p className="viewer-caption" aria-live="polite">
          {open?.altText}
        </p>
        <div className="viewer-controls">
          {hasSeveral && (
            <button type="button" onClick={(event) => stepOnClick(event, -1)}>
              Previous
            </button>
          )}
          <button type="button" ref={closeButton}>
            Close
          </button>
          {hasSeveral && (
            <button type="button" onClick={(event) => stepOnClick(event, 1)}>
              Next
            </button>
          )}
        </div>
      </dialog>
    </>
  )
}
