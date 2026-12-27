import type { CSSProperties, ReactNode } from 'react'

type Definition = { label: string; value: ReactNode }

type DefinitionListProps = { items: Definition[]; className?: string; style?: CSSProperties }

export function DefinitionList({ items, className, style }: DefinitionListProps) {
  return (
    <dl className={className} style={style}>
      {items.map(({ label, value }) => (
        <div key={label}>
          <dt>{label}</dt>
          <dd>{value}</dd>
        </div>
      ))}
    </dl>
  )
}
