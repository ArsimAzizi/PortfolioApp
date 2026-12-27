import { Link } from 'react-router'
import type { Site } from '../api/types'

export function Header({ site, tone = 'dark' }: { site: Site; tone?: 'dark' | 'light' }) {
  return (
    <header className={`site-header site-header-${tone}`}>
      <div className="container site-header-row">
        <Link className="brand" to="/">
          {site.fullName}
        </Link>
        <nav aria-label="Main">
          <Link to="/#projects">Projects</Link>
          <Link to="/#how-i-work">How I work</Link>
          <Link to="/#skills">Skills</Link>
          <Link to="/#contact">Contact</Link>
        </nav>
        {site.hasCv && (
          <a className="header-cv" href="/cv">
            Download PDF
          </a>
        )}
      </div>
    </header>
  )
}
