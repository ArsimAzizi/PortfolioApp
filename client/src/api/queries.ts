import { keepPreviousData, QueryCache, QueryClient, useQuery } from '@tanstack/react-query'
import { ApiError, get, getSession } from './client'
import type { EditableProject, Message, Profile, Project, ProjectRow, Site, Stats } from './types'

export const queryKeys = {
  site: ['site'],
  projects: ['project'],
  project: (slug: string) => ['project', slug],
  session: ['session'],
  admin: ['admin'],
  allStats: ['admin', 'stats'],
  stats: (days: number) => ['admin', 'stats', days],
  projectRows: ['admin', 'projects'],
  editableProject: (id: number | null) => ['admin', 'project', id],
  profile: ['admin', 'profile'],
  allMessages: ['admin', 'messages'],
  messages: (archived: boolean) => ['admin', 'messages', archived],
} as const

const isClientError = (error: unknown) => error instanceof ApiError && error.status >= 400 && error.status < 500

export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 60_000,
      retry: (count, error) => count < 2 && !isClientError(error),
    },
  },
  queryCache: new QueryCache({
    onError: (error, query) => {
      if (error instanceof ApiError && error.status === 401 && query.queryKey[0] !== queryKeys.session[0]) {
        refresh(queryKeys.session)
      }
    },
  }),
})

export function readInitialData() {
  const text = document.getElementById('initial-data')?.textContent
  if (!text) return
  const { site, project } = JSON.parse(text) as { site?: Site; project?: Project }
  if (site) queryClient.setQueryData(queryKeys.site, site)
  if (project) queryClient.setQueryData(queryKeys.project(project.slug), project)
}

export function refresh(...keys: (readonly unknown[])[]) {
  for (const queryKey of keys) void queryClient.invalidateQueries({ queryKey })
}

export function refreshPublicPages() {
  refresh(queryKeys.site, queryKeys.projects)
}

export const useSite = () => useQuery({ queryKey: queryKeys.site, queryFn: () => get<Site>('/api/site') })

export const useProject = (slug: string) =>
  useQuery({
    queryKey: queryKeys.project(slug),
    queryFn: () => get<Project>(`/api/projects/${encodeURIComponent(slug)}`),
  })

export const useSession = () => useQuery({ queryKey: queryKeys.session, queryFn: getSession, staleTime: 0 })

export const useStats = (days: number) =>
  useQuery({
    queryKey: queryKeys.stats(days),
    queryFn: () => get<Stats>(`/api/admin/stats?days=${days}`),
    staleTime: 0,
    placeholderData: keepPreviousData,
  })

export const useProjectRows = () =>
  useQuery({ queryKey: queryKeys.projectRows, queryFn: () => get<ProjectRow[]>('/api/admin/projects') })

export const useEditableProject = (id: number | null) =>
  useQuery({
    queryKey: queryKeys.editableProject(id),
    queryFn: () => get<EditableProject>(`/api/admin/projects/${id}`),
    enabled: id !== null,
    staleTime: Infinity,
  })

export const useProfile = () =>
  useQuery({ queryKey: queryKeys.profile, queryFn: () => get<Profile>('/api/admin/profile'), staleTime: Infinity })

export const useMessages = (archived: boolean) =>
  useQuery({
    queryKey: queryKeys.messages(archived),
    queryFn: () => get<Message[]>(`/api/admin/messages?archived=${archived}`),
    staleTime: 0,
  })
