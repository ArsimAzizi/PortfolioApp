import { useState } from 'react'
import { Link } from 'react-router'
import { useStats } from '../../api/queries'
import type { Stats } from '../../api/types'
import { DefinitionList } from '../../components/DefinitionList'
import { formatNumber } from '../../lib/format'
import { CountTable } from '../components/CountTable'
import { DayChart } from '../components/DayChart'
import { PageTitle } from '../components/PageTitle'
import { QueryStatus } from '../components/QueryStatus'

const periods = [7, 30, 90]

export function OverviewPage() {
  const [days, setDays] = useState(30)
  const stats = useStats(days)

  return (
    <>
      <PageTitle title="Overview">
        <label>
          Show{' '}
          <select value={days} onChange={(e) => setDays(Number(e.target.value))}>
            {periods.map((period) => (
              <option key={period} value={period}>
                last {period} days
              </option>
            ))}
          </select>
        </label>
      </PageTitle>
      <QueryStatus query={stats} />
      {stats.data && (
        <div className={stats.isPlaceholderData ? 'refreshing' : undefined}>
          <StatsPanels stats={stats.data} />
        </div>
      )}
    </>
  )
}

function StatsPanels({ stats }: { stats: Stats }) {
  return (
    <>
      <DefinitionList
        className="numbers"
        items={[
          { label: 'Page views', value: formatNumber(stats.totalViews) },
          { label: 'PDF downloads', value: formatNumber(stats.cvDownloads) },
          {
            label: 'Unread messages',
            value: <Link to="/admin/messages">{formatNumber(stats.unreadMessages)}</Link>,
          },
        ]}
      />
      <section className="panel">
        <h2>Page views per day</h2>
        <DayChart days={stats.byDay} />
      </section>
      <section className="panel">
        <h2>Pages</h2>
        {stats.byPage.length === 0 ? (
          <p>No page has been opened in this time. Your own visits are not counted while you are signed in.</p>
        ) : (
          <CountTable
            heading="Page"
            rows={stats.byPage.map(({ path, title, count }) => ({ key: path, label: title, count }))}
          />
        )}
      </section>
      <p className="side-note">
        A view is one opened page, not one person. Days are counted in UTC, and nothing about the visitor is stored.
        {!stats.emailConfigured &&
          ' New messages are not sent to your email yet. README.md explains how to turn that on.'}
      </p>
    </>
  )
}
