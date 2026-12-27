import type { TitledText } from '../../api/types'
import type { ListColumn } from '../components/ListEditor'

const emptyItem: TitledText = { title: '', text: '' }

export function titledTextList(textLabel = 'Text', rows = 3) {
  const columns: ListColumn<TitledText>[] = [
    { name: 'title', label: 'Title' },
    { name: 'text', label: textLabel, rows },
  ]
  return { columns, emptyItem }
}
