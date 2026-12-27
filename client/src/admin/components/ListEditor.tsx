import type { FieldErrors } from '../../api/client'
import { TextField } from '../../components/TextField'
import { moveItem } from '../../lib/moveItem'
import { MoveButtons } from './MoveButtons'

type ListColumn<T> = { name: keyof T & string; label: string; rows?: number; type?: 'text' | 'date' }

type ListEditorProps<T> = {
  title: string
  itemName: string
  path: string
  columns: ListColumn<T>[]
  items: T[]
  emptyItem: T
  errors: FieldErrors
  onChange: (items: T[]) => void
}

export function ListEditor<T extends Record<keyof T, string | null>>({
  title,
  itemName,
  path,
  columns,
  items,
  emptyItem,
  errors,
  onChange,
}: ListEditorProps<T>) {
  function update(index: number, name: keyof T, value: string) {
    onChange(items.map((item, i) => (i === index ? { ...item, [name]: value } : item)))
  }

  return (
    <section className="panel">
      <fieldset className="list-editor">
        <legend>{title}</legend>
        <ol>
          {items.map((item, index) => (
            <li key={index}>
              <div className="list-fields">
                {columns.map(({ name, ...column }) => (
                  <TextField
                    key={name}
                    {...column}
                    value={item[name]}
                    onChange={(value) => update(index, name, value)}
                    error={errors[`${path}[${index}].${name}`]}
                  />
                ))}
              </div>
              <MoveButtons
                name={`${itemName} ${index + 1}`}
                index={index}
                count={items.length}
                onMove={(from, to) => onChange(moveItem(items, from, to))}
              >
                <button
                  type="button"
                  className="small-button"
                  aria-label={`Remove ${itemName} ${index + 1}`}
                  onClick={() => onChange(items.filter((_, i) => i !== index))}
                >
                  Remove
                </button>
              </MoveButtons>
            </li>
          ))}
        </ol>
        {errors[path] && <p className="field-error">{errors[path]}</p>}
        <button type="button" className="small-button" onClick={() => onChange([...items, emptyItem])}>
          Add {itemName}
        </button>
      </fieldset>
    </section>
  )
}
