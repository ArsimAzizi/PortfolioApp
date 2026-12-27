import { useMutation } from '@tanstack/react-query'
import type { ReactNode } from 'react'
import { Link, NavLink } from 'react-router'
import { change, forgetToken } from '../../api/client'
import { queryClient, queryKeys, useStats } from '../../api/queries'
import { ErrorMessage } from '../../components/ErrorMessage'
import { SkipLink } from '../../components/SkipLink'

export function AdminLayout({ email, children }: { email: string | null; children: ReactNode }) {
  const unread = useStats(30).data?.unreadMessages ?? 0
  const signOut = useMutation({
    mutationFn: () => change('DELETE', '/api/session'),
    onSuccess: async () => {
      forgetToken()
      queryClient.removeQueries({ queryKey: queryKeys.admin })
      await queryClient.invalidateQueries({ queryKey: queryKeys.session })
    },
  })

  return (
    <div className="admin">
      <SkipLink />
      <header className="admin-side">
        <Link className="admin-home" to="/">
          View the site
        </Link>
        <nav aria-label="Admin">
          <NavLink to="/admin" end>
            Overview
          </NavLink>
          <NavLink to="/admin/messages">
            Messages
            {unread > 0 && (
              <span className="count" aria-label={`${unread} unread`}>
                {unread}
              </span>
            )}
          </NavLink>
          <NavLink to="/admin/projects">Projects</NavLink>
          <NavLink to="/admin/profile">Profile</NavLink>
          <NavLink to="/admin/account">Account</NavLink>
        </nav>
        <div className="admin-who">
          <p>{email}</p>
          <button type="button" className="link-button" disabled={signOut.isPending} onClick={() => signOut.mutate()}>
            Sign out
          </button>
          <ErrorMessage error={signOut.error} />
        </div>
      </header>
      <main className="admin-main" id="main">{children}</main>
    </div>
  )
}
