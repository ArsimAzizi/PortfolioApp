import { Link } from 'react-router'
import type { ProjectSummary } from '../../api/types'
import { Facts } from '../../components/Facts'
import { Shot } from '../../components/Shot'
import { TagList } from '../../components/TagList'
import { accentStyle } from '../../lib/accentStyle'
import { isWide } from '../../lib/pictures'

type ProjectRowProps = { project: ProjectSummary; preferredScreen: number }

export function ProjectRow({ project, preferredScreen }: ProjectRowProps) {
  const screens = project.images.filter(isWide)
  const picture = screens[preferredScreen] ?? screens[0] ?? project.images[0]
  const address = `/projects/${project.slug}`

  return (
    <article className="project">
      {picture && (
        <Link className="project-panel" to={address} style={accentStyle(project.accent)} tabIndex={-1} aria-hidden="true">
          <Shot picture={picture} />
        </Link>
      )}
      <div className="project-copy">
        <h3>
          <Link to={address}>{project.name}</Link>
        </h3>
        <p className="project-tagline">{project.tagline}</p>
        <p>{project.summary}</p>
        <Facts
          items={[
            { label: 'Size', value: project.size },
            { label: 'When', value: project.period },
          ]}
        />
        <TagList items={project.technologies} />
        <Link className="button button-ink" to={address}>
          Read about {project.name}
        </Link>
      </div>
    </article>
  )
}
