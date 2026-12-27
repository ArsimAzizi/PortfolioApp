import type { Site } from '../../api/types'
import { Header } from '../../components/Header'
import { Shot } from '../../components/Shot'
import { isPhone, isWide } from '../../lib/pictures'

export function Hero({ site }: { site: Site }) {
  const pictures = site.projects.flatMap((project) => project.images)
  const screen = pictures.find(isWide)
  const phone = pictures.find(isPhone)

  return (
    <div className="hero">
      <Header site={site} />
      <div className="container hero-row">
        <div className="hero-copy">
          <h1>{site.headline}</h1>
          <p className="hero-intro">{site.intro}</p>
          <div className="actions">
            <a className="button button-light" href="#projects">
              See the projects
            </a>
            <a className="button button-outline" href="#contact">
              Contact me
            </a>
          </div>
          {site.availability && <p className="availability">{site.availability}</p>}
        </div>
        {screen && (
          <div className="hero-shots">
            <Shot picture={screen} eager />
            {phone && <Shot picture={phone} eager />}
          </div>
        )}
      </div>
    </div>
  )
}
