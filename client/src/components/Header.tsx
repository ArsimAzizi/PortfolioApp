import { Link } from 'react-router'
import type { Site } from '../api/types'

export function Header({ site, tone = 'dark' }: { site: Site; tone?: 'dark' | 'light' }) {
  const links = [
    { to: '/#projects', label: 'Projects', isShown: true },
    { to: '/#how-i-work', label: 'How I work', isShown: site.principles.length > 0 },
    { to: '/#skills', label: 'Skills', isShown: site.skills.length > 0 },
    { to: '/#contact', label: 'Contact', isShown: true },
  ]

  return (
    <header className={`site-header site-header-${tone}`}>
      <div className="container site-header-row">
        <Link className="brand" to="/">
          {site.fullName}
        </Link>
        <nav aria-label="Main">
          {links.map(
            ({ to, label, isShown }) =>
              isShown && (
                <Link key={to} to={to}>
                  {label}
                </Link>
              ),
          )}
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
