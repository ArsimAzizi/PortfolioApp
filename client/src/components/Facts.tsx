import type { ComponentProps } from 'react'
import { DefinitionList } from './DefinitionList'

type FactsProps = { items: ComponentProps<typeof DefinitionList>['items']; stacked?: boolean }

export function Facts({ items, stacked = false }: FactsProps) {
  return (
    <DefinitionList
      className={stacked ? 'facts facts-stacked' : 'facts'}
      items={items.filter((item) => item.value)}
    />
  )
}
