import { useState } from 'react'
import type { DayCount } from '../../api/types'
import { formatWeekday } from '../../lib/format'
import { CountTable } from './CountTable'

const smallestScale = 4

export function DayChart({ days }: { days: DayCount[] }) {
  const [activeDay, setActiveDay] = useState<string | null>(null)
  const highest = Math.max(0, ...days.map((day) => day.count))
  const top = Math.max(smallestScale, highest + (highest % 2))
  const active = days.find((day) => day.day === activeDay)
  const first = days[0]
  const last = days.at(-1)

  return (
    <figure className="chart">
      <p className="chart-reading">
        {active
          ? `${formatWeekday(active.day)}: ${active.count} ${active.count === 1 ? 'view' : 'views'}`
          : `Most on one day: ${highest}`}
      </p>
      <div className="chart-area" aria-hidden="true" onPointerLeave={() => setActiveDay(null)}>
        <span className="chart-line chart-line-top">{top}</span>
        <span className="chart-line chart-line-half">{top / 2}</span>
        <div className="bars">
          {days.map(({ day, count }) => (
            <div
              key={day}
              className={day === activeDay ? 'bar bar-active' : 'bar'}
              onPointerEnter={() => setActiveDay(day)}
            >
              <span style={{ height: `${(count / top) * 100}%` }} />
            </div>
          ))}
        </div>
      </div>
      <div className="chart-days" aria-hidden="true">
        <span>{first && formatWeekday(first.day)}</span>
        <span>{last && formatWeekday(last.day)}</span>
      </div>
      <details>
        <summary>Show as a table</summary>
        <CountTable
          heading="Day"
          rows={[...days].reverse().map(({ day, count }) => ({ key: day, label: formatWeekday(day), count }))}
        />
      </details>
    </figure>
  )
}
