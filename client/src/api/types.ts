export type Picture = { id: number; url: string; altText: string; width: number; height: number }
export type TitledText = { title: string; text: string }
export type Layer = { name: string; role: string }
export type SkillGroup = { name: string; items: string }
export type Language = { name: string; level: string; details: string | null }
export type LogEntry = { date: string; text: string }

type ProjectSummaryFields = {
  slug: string
  name: string
  tagline: string
  summary: string
  period: string
  size: string
  accent: string
  technologies: string[]
}

type ProjectDetailFields = {
  repoUrl: string | null
  liveUrl: string | null
  codeNote: string | null
  isPublished: boolean
  highlights: TitledText[]
  layers: Layer[]
}

export type ProjectSummary = ProjectSummaryFields & { images: Picture[] }
export type Project = ProjectSummary & ProjectDetailFields
export type ProjectDraft = ProjectSummaryFields & ProjectDetailFields & { version: string }
export type EditableProject = ProjectDraft & { id: number; updatedUtc: string; images: Picture[] }

export type ProjectRow = {
  id: number
  slug: string
  name: string
  tagline: string
  isPublished: boolean
  updatedUtc: string
  coverUrl: string | null
}

type OwnerFields = {
  fullName: string
  headline: string
  intro: string
  availability: string
  contactHeading: string
  contactText: string
  publicEmail: string | null
  linkedInUrl: string | null
  gitHubUrl: string | null
  hasCv: boolean
  principles: TitledText[]
  skills: SkillGroup[]
  languages: Language[]
  workLog: LogEntry[]
}

export type Site = OwnerFields & {
  education: { title: string; details: string }[]
  projects: ProjectSummary[]
}

export type Profile = OwnerFields & { version: string; education: TitledText[] }

export type Session = { signedIn: boolean; email: string | null; needsSetup: boolean; csrfToken: string }

export type Message = {
  id: number
  name: string
  email: string
  body: string
  receivedUtc: string
  isRead: boolean
  isArchived: boolean
}

export type DayCount = { day: string; count: number }
export type PageCount = { path: string; title: string; count: number }

export type Stats = {
  days: number
  totalViews: number
  cvDownloads: number
  unreadMessages: number
  emailConfigured: boolean
  byDay: DayCount[]
  byPage: PageCount[]
}
