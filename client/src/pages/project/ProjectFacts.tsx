import type { Project } from '../../api/types'
import { Facts } from '../../components/Facts'
import { TagList } from '../../components/TagList'
import { withoutScheme } from '../../lib/format'

export function ProjectFacts({ project }: { project: Project }) {
  return (
    <aside aria-label="Facts">
      <Facts
        stacked
        items={[
          { label: 'When', value: project.period },
          { label: 'Size', value: project.size },
          {
            label: 'Built with',
            value: project.technologies.length > 0 && <TagList items={project.technologies} />,
          },
          { label: 'Code', value: project.repoUrl ? <ExternalLink url={project.repoUrl} /> : project.codeNote },
          { label: 'Live', value: project.liveUrl && <ExternalLink url={project.liveUrl} /> },
        ]}
      />
    </aside>
  )
}

function ExternalLink({ url }: { url: string }) {
  return <a href={url}>{withoutScheme(url)}</a>
}
