const numbers = new Intl.NumberFormat('en')
const dateTimes = new Intl.DateTimeFormat('en-GB', { dateStyle: 'medium', timeStyle: 'short' })
const dates = new Intl.DateTimeFormat('en-GB', { day: 'numeric', month: 'short', year: 'numeric' })
const weekdays = new Intl.DateTimeFormat('en-GB', { weekday: 'short', day: 'numeric', month: 'short' })

const atMidnight = (day: string) => new Date(`${day}T00:00:00`)

export const formatNumber = (value: number) => numbers.format(value)
export const formatDateTime = (utc: string) => dateTimes.format(new Date(utc))
export const formatDate = (day: string) => dates.format(atMidnight(day))
export const formatWeekday = (day: string) => weekdays.format(atMidnight(day))

export const withoutScheme = (url: string) => url.replace(/^https?:\/\//, '')
