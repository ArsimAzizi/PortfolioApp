import type { Session } from './types'

export type FieldErrors = Record<string, string>

export class ApiError extends Error {
  readonly status: number
  readonly fields: FieldErrors

  constructor(status: number, message: string, fields: FieldErrors = {}) {
    super(message)
    this.status = status
    this.fields = fields
  }
}

export function fieldErrors(error: unknown): FieldErrors {
  return error instanceof ApiError ? error.fields : {}
}

export function hasFieldErrors(error: unknown): boolean {
  return Object.keys(fieldErrors(error)).length > 0
}

type Problem = { type?: string; title?: string; errors?: Record<string, string[]> }

let csrfToken: string | null = null

export function forgetToken() {
  csrfToken = null
}

export async function getSession(): Promise<Session> {
  const session = await send<Session>('/api/session', { method: 'GET' })
  csrfToken = session.csrfToken
  return session
}

export function get<T>(path: string): Promise<T> {
  return send<T>(path, { method: 'GET' })
}

export async function change<T = void>(method: 'POST' | 'PUT' | 'DELETE', path: string, body?: unknown): Promise<T> {
  try {
    return await sendWithToken<T>(method, path, body)
  } catch (error) {
    if (error instanceof ExpiredToken) {
      forgetToken()
      return sendWithToken<T>(method, path, body)
    }
    throw error
  }
}

class ExpiredToken extends ApiError {}

async function sendWithToken<T>(method: string, path: string, body: unknown): Promise<T> {
  const token = csrfToken ?? (await getSession()).csrfToken
  const isForm = body instanceof FormData
  return send<T>(path, {
    method,
    headers: { 'X-CSRF-TOKEN': token, ...(isForm || body === undefined ? {} : { 'Content-Type': 'application/json' }) },
    body: isForm ? body : body === undefined ? undefined : JSON.stringify(body),
  })
}

async function send<T>(path: string, request: RequestInit): Promise<T> {
  let answer: Response
  try {
    answer = await fetch(path, request)
  } catch {
    throw new ApiError(0, 'The server does not answer. Check your connection and try again.')
  }

  if (answer.ok) {
    const isJson = answer.headers.get('Content-Type')?.includes('json')
    return (isJson ? await answer.json() : undefined) as T
  }

  const problem: Problem = await answer.json().catch(() => ({}))
  if (problem.type === 'csrf') {
    throw new ExpiredToken(answer.status, problem.title ?? '')
  }
  if (problem.errors) {
    const fields = Object.fromEntries(Object.entries(problem.errors).map(([name, messages]) => [name, messages[0] ?? '']))
    throw new ApiError(answer.status, 'Some fields need your attention.', fields)
  }
  throw new ApiError(answer.status, problem.title ?? messageFor(answer.status))
}

function messageFor(status: number) {
  switch (status) {
    case 401:
      return 'You are signed out. Sign in again.'
    case 404:
      return 'This does not exist any more.'
    case 413:
      return 'This file is too large.'
    default:
      return 'Something went wrong on the server. Try again in a moment.'
  }
}
