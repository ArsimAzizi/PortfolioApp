import { useSite } from '../../api/queries'
import { DefinitionList } from '../../components/DefinitionList'
import { Footer } from '../../components/Footer'
import { SkipLink } from '../../components/SkipLink'
import { usePage } from '../../hooks/usePage'
import { LoadingPage } from '../LoadingPage'
import { Background } from './Background'
import { Hero } from './Hero'
import { ProjectRow } from './ProjectRow'

export function HomePage() {
  const { data: site, error, refetch } = useSite()
  usePage(site && `${site.fullName}, .NET developer`, '/')
  if (!site) return <LoadingPage error={error} retry={refetch} />

  return (
    <>
      <SkipLink />
      <Hero site={site} />
      <main id="main">
        <section className="container projects" id="projects" aria-labelledby="projects-title">
          <h2 id="projects-title">Projects</h2>
          {site.projects.map((project, index) => (
            <ProjectRow key={project.slug} project={project} preferredScreen={index === 0 ? 1 : 0} />
          ))}
          {site.projects.length === 0 && <p>New projects are on the way.</p>}
        </section>

        {site.principles.length > 0 && (
          <section className="band" id="how-i-work" aria-labelledby="how-title">
            <div className="container">
              <h2 id="how-title">How I work</h2>
              <div className="principles">
                {site.principles.map((principle) => (
                  <div key={principle.title}>
                    <h3>{principle.title}</h3>
                    <p>{principle.text}</p>
                  </div>
                ))}
              </div>
            </div>
          </section>
        )}

        {site.skills.length > 0 && (
          <section className="container skills" id="skills" aria-labelledby="skills-title">
            <h2 id="skills-title">Skills</h2>
            <DefinitionList items={site.skills.map(({ name, items }) => ({ label: name, value: items }))} />
          </section>
        )}

        <Background site={site} />
      </main>
      <Footer site={site} />
    </>
  )
}
