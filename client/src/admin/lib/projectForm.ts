import type { ProjectDraft } from '../../api/types'

export type ProjectForm = Omit<ProjectDraft, 'technologies'> & { technologies: string }

const emptyProject: ProjectDraft = {
  version: '00000000-0000-0000-0000-000000000000',
  name: '',
  slug: '',
  tagline: '',
  summary: '',
  period: '',
  size: '',
  repoUrl: '',
  liveUrl: '',
  codeNote: '',
  accent: '#ECE8FB',
  isPublished: false,
  technologies: [],
  highlights: [],
  layers: [],
}

export const toForm = (project: ProjectDraft): ProjectForm => ({ ...project, technologies: project.technologies.join(', ') })

export const toProject = (form: ProjectForm): ProjectDraft => ({
  ...form,
  technologies: form.technologies
    .split(',')
    .map((technology) => technology.trim())
    .filter(Boolean),
})

export const newProject = toForm(emptyProject)
