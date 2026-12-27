import type { Site } from '../api/types'
import { ContactForm } from './ContactForm'

export function Footer({ site }: { site: Site }) {
  const links = [
    { label: site.publicEmail, href: site.publicEmail && `mailto:${site.publicEmail}` },
    { label: 'LinkedIn', href: site.linkedInUrl },
    { label: 'GitHub', href: site.gitHubUrl },
    { label: 'Portfolio as PDF', href: site.hasCv && '/cv' },
  ]

  return (
    <footer className="closing">
      <section className="container contact" id="contact" aria-labelledby="contact-title">
        <div>
          <h2 id="contact-title">{site.contactHeading}</h2>
          {site.contactText && <p className="contact-text">{site.contactText}</p>}
          <ul className="contact-links">
            {links.map(
              ({ label, href }) =>
                href && (
                  <li key={label}>
                    <a href={href}>{label}</a>
                  </li>
                ),
            )}
          </ul>
        </div>
        <ContactForm />
      </section>
      <div className="container footer-line">
        <p>{site.fullName}</p>
        <p>This site is my own React and ASP.NET Core MVC app.</p>
      </div>
    </footer>
  )
}
