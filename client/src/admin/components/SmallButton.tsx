import type { ComponentProps } from 'react'

const toneClasses = {
  plain: 'small-button',
  strong: 'small-button small-button-strong',
  danger: 'small-button danger',
  'danger-solid': 'small-button danger-solid',
}

type SmallButtonProps = Omit<ComponentProps<'button'>, 'type' | 'className'> & { tone?: keyof typeof toneClasses }

export function SmallButton({ tone = 'plain', ...props }: SmallButtonProps) {
  return <button {...props} type="button" className={toneClasses[tone]} />
}
