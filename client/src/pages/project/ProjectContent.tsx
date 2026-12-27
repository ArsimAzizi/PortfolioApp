import { useId, type ReactNode } from 'react'
import { Link } from 'react-router'
import type { Project, ProjectSummary, Site } from '../../api/types'
import { DefinitionList } from '../../components/DefinitionList'
import { Footer } from '../../components/Footer'
import { Gallery } from '../../components/Gallery'
import { Header } from '../../components/Header'
import { Shot } from '../../components/Shot'
import { SkipLink } from '../../components/SkipLink'
import { accentStyle } from '../../lib/accentStyle'
import { isWide } from '../../lib/pictures'
import { ProjectFacts } from './ProjectFacts'

export function ProjectContent({ site, project }: { site: Site; project: Project }) {
  const cover = project.images.find(isWide) ?? project.images[0]
  const otherPictures = project.images.filter((picture) => picture !== cover)
  const next = nextProject(site.projects, project.slug)

  return (
    <>
      <SkipLink />
      <div className={cover ? 'project-top project-top-cover' : 'project-top'} style={accentStyle(project.accent)}>
        <Header site={site} tone="light" />
        <div className="container">
          {!project.isPublished && <p className="draft-note">This is a draft. Only you can see it.</p>}
          <h1>{project.name}</h1>
          <p className="project-lead">{project.tagline}</p>
        </div>
      </div>
      <main id="main" className="container">
        {cover && (
          <div className="project-cover">
            <Shot picture={cover} eager />
          </div>
        )}
        <div className="project-body">
          <div>
            <p className="project-summary">{project.summary}</p>
            {project.highlights.length > 0 && (
              <Section title="What is worth a look">
                <DefinitionList
                  className="highlights"
                  items={project.highlights.map(({ title, text }) => ({ label: title, value: text }))}
                />
              </Section>
            )}
          </div>
          <ProjectFacts project={project} />
        </div>
        {project.layers.length > 0 && (
          <Section title="How the solution is split">
            <DefinitionList
              className="layers"
              style={accentStyle(project.accent)}
              items={project.layers.map(({ name, role }) => ({ label: name, value: role }))}
            />
          </Section>
        )}
        {otherPictures.length > 0 && (
          <Section title="More screens">
            <Gallery key={project.slug} pictures={otherPictures} />
          </Section>
        )}
        {next && (
          <p className="next-project">
            Next project: <Link to={`/projects/${next.slug}`}>{next.name}</Link>
          </p>
        )}
      </main>
      <Footer site={site} />
    </>
  )
}

function Section({ title, children }: { title: string; children: ReactNode }) {
  const titleId = useId()
  return (
    <section className="project-section" aria-labelledby={titleId}>
      <h2 id={titleId}>{title}</h2>
      {children}
    </section>
  )
}

function nextProject(projects: ProjectSummary[], slug: string) {
  const current = projects.findIndex((project) => project.slug === slug)
  const next = projects[(current + 1) % projects.length]
  return next?.slug === slug ? undefined : next
}
