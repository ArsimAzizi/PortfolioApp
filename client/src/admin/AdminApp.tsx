import { Route, Routes } from 'react-router'
import { useSession } from '../api/queries'
import { usePage } from '../hooks/usePage'
import { LoadingPage } from '../pages/LoadingPage'
import { AdminLayout } from './components/AdminLayout'
import { PageTitle } from './components/PageTitle'
import { AccountPage } from './pages/AccountPage'
import { LoginPage } from './pages/LoginPage'
import { MessagesPage } from './pages/MessagesPage'
import { OverviewPage } from './pages/OverviewPage'
import { ProfilePage } from './pages/ProfilePage'
import { ProjectEditPage } from './pages/ProjectEditPage'
import { ProjectsPage } from './pages/ProjectsPage'
import { SetupPage } from './pages/SetupPage'
import '../styles/admin.css'

export function Component() {
  const session = useSession()

  if (!session.data?.signedIn) return <SignedOut session={session} />
  return (
    <AdminLayout email={session.data.email}>
      <Routes>
        <Route index element={<OverviewPage />} />
        <Route path="messages" element={<MessagesPage />} />
        <Route path="projects" element={<ProjectsPage />} />
        <Route path="projects/new" element={<ProjectEditPage key="new" />} />
        <Route path="projects/:id" element={<ProjectEditPage />} />
        <Route path="profile" element={<ProfilePage />} />
        <Route path="account" element={<AccountPage />} />
        <Route path="*" element={<PageTitle title="There is no page here" />} />
      </Routes>
    </AdminLayout>
  )
}

function SignedOut({ session }: { session: ReturnType<typeof useSession> }) {
  usePage('Admin')

  if (!session.data) return <LoadingPage error={session.error} retry={session.refetch} />
  return session.data.needsSetup ? <SetupPage /> : <LoginPage />
}
