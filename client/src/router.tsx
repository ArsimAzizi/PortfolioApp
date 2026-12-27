import { createBrowserRouter, Outlet, ScrollRestoration } from 'react-router'
import { CrashPage } from './pages/CrashPage'
import { HomePage } from './pages/home/HomePage'
import { NotFoundPage } from './pages/NotFoundPage'
import { ProjectPage } from './pages/project/ProjectPage'

function Root() {
  return (
    <>
      <Outlet />
      <ScrollRestoration />
    </>
  )
}

export const router = createBrowserRouter([
  {
    element: <Root />,
    errorElement: <CrashPage />,
    hydrateFallbackElement: <></>,
    children: [
      { path: '/', element: <HomePage /> },
      { path: '/projects/:slug', element: <ProjectPage /> },
      { path: '/admin/*', lazy: () => import('./admin/AdminApp') },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
])
