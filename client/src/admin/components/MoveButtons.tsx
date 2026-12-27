import type { ReactNode } from 'react'
import { SmallButton } from './SmallButton'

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
      <SmallButton
        aria-label={`Move ${name} up`}
        disabled={disabled || index === 0}
        onClick={() => onMove(index, index - 1)}
      >
        Up
      </SmallButton>
      <SmallButton
        aria-label={`Move ${name} down`}
        disabled={disabled || index === count - 1}
        onClick={() => onMove(index, index + 1)}
      >
        Down
      </SmallButton>
      {children}
    </div>
  )
}
