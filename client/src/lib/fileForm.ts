export function fileForm(file: File | null, fields: Record<string, string> = {}): FormData {
  const form = new FormData()
  if (file) form.append('file', file)
  for (const [name, value] of Object.entries(fields)) form.append(name, value)
  return form
}
