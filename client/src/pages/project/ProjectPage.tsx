import { useParams } from 'react-router'
import { ApiError } from '../../api/client'
import { useProject, useSite } from '../../api/queries'
import { usePage } from '../../hooks/usePage'
import { LoadingPage } from '../LoadingPage'
import { NotFoundPage } from '../NotFoundPage'
import { ProjectContent } from './ProjectContent'

export function ProjectPage() {
  const { slug = '' } = useParams()
  const site = useSite()
  const project = useProject(slug)
  usePage(
    project.data && site.data && `${project.data.name}, a project by ${site.data.fullName}`,
    project.data && `/projects/${slug}`,
  )

  function retry() {
    void site.refetch()
    void project.refetch()
  }

  if (project.error instanceof ApiError && project.error.status === 404) return <NotFoundPage />
  if (!site.data || !project.data) return <LoadingPage error={project.error ?? site.error} retry={retry} />
  return <ProjectContent site={site.data} project={project.data} />
}
