import { Link } from 'react-router'
import { useSite } from '../api/queries'
import { Header } from '../components/Header'
import { usePage } from '../hooks/usePage'

export function NotFoundPage() {
  const { data: site } = useSite()
  usePage(site ? `Page not found, ${site.fullName}` : 'Page not found')

  return (
    <>
      {site && <Header site={site} tone="light" />}
      <main className="container lone-page">
        <h1>There is no page here</h1>
        <p>The address may be old or mistyped. These pages do exist:</p>
        <ul>
          <li>
            <Link to="/">Home</Link>
          </li>
          {site?.projects.map((project) => (
            <li key={project.slug}>
              <Link to={`/projects/${project.slug}`}>{project.name}</Link>
            </li>
          ))}
        </ul>
      </main>
    </>
  )
}
