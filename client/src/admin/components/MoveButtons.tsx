import type { ReactNode } from 'react'

type MoveButtonsProps = {
  name: string
  index: number
  count: number
  disabled?: boolean
  onMove: (from: number, to: number) => void
  children?: ReactNode
}

export function MoveButtons({ name, index, count, disabled = false, onMove, children }: MoveButtonsProps) {
  return (
    <div className="row-buttons">
      <button
        type="button"
        className="small-button"
        aria-label={`Move ${name} up`}
        disabled={disabled || index === 0}
        onClick={() => onMove(index, index - 1)}
      >
        Up
      </button>
      <button
        type="button"
        className="small-button"
        aria-label={`Move ${name} down`}
        disabled={disabled || index === count - 1}
        onClick={() => onMove(index, index + 1)}
      >
        Down
      </button>
      {children}
    </div>
  )
}
