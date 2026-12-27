export const formatNumber = (value: number) => value.toLocaleString('en')

export const formatDateTime = (utc: string) =>
  new Date(utc).toLocaleString('en-GB', { dateStyle: 'medium', timeStyle: 'short' })

export const formatDate = (day: string) =>
  formatDay(day, { day: 'numeric', month: 'short', year: 'numeric' })

export const formatWeekday = (day: string) =>
  formatDay(day, { weekday: 'short', day: 'numeric', month: 'short' })

export const withoutScheme = (url: string) => url.replace(/^https?:\/\//, '')

function formatDay(day: string, options: Intl.DateTimeFormatOptions) {
  return new Date(`${day}T00:00:00`).toLocaleDateString('en-GB', options)
}
