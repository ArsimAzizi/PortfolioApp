import type { FieldErrors } from '../api/client'

export type TextKey<T> = { [K in keyof T]: T[K] extends string | null ? K : never }[keyof T] & string

export function createTextBinder<T extends object>(values: T, errors: FieldErrors, set: (part: Partial<T>) => void) {
  return (name: TextKey<T>) => ({
    value: values[name] as string | null,
    onChange: (value: string) => set({ [name]: value } as Partial<T>),
    error: errors[name],
  })
}
