import type { Site } from '../../api/types'
import { formatDate } from '../../lib/format'

export function Background({ site }: { site: Site }) {
  const hasEducation = site.education.length > 0 || site.languages.length > 0
  if (!hasEducation && site.workLog.length === 0) return null

  return (
    <div className="container background">
      {hasEducation && (
        <section aria-labelledby="education-title">
          <h2 id="education-title">Education and languages</h2>
          {site.education.map((item) => (
            <Entry key={item.title} title={item.title} text={item.details} />
          ))}
          {site.languages.map((language) => (
            <Entry key={language.name} title={`${language.name}, ${language.level}`} text={language.details} />
          ))}
        </section>
      )}
      {site.workLog.length > 0 && (
        <section aria-labelledby="log-title">
          <h2 id="log-title">Work log</h2>
          <ol className="log">
            {site.workLog.map((entry) => (
              <li key={entry.date + entry.text}>
                <time dateTime={entry.date}>{formatDate(entry.date)}</time>
                <span>{entry.text}</span>
              </li>
            ))}
          </ol>
        </section>
      )}
    </div>
  )
}

function Entry({ title, text }: { title: string; text: string | null }) {
  return (
    <div className="entry">
      <h3>{title}</h3>
      {text && <p>{text}</p>}
    </div>
  )
}
