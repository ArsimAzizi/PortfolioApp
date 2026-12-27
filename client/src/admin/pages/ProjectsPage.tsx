import { useMutation } from '@tanstack/react-query'
import { Link } from 'react-router'
import { change } from '../../api/client'
import { queryKeys, refresh, refreshPublicPages, useProjectRows } from '../../api/queries'
import { ErrorMessage } from '../../components/ErrorMessage'
import { formatDateTime } from '../../lib/format'
import { moveItem } from '../../lib/moveItem'
import { MoveButtons } from '../components/MoveButtons'
import { PageTitle } from '../components/PageTitle'
import { QueryStatus } from '../components/QueryStatus'

export function ProjectsPage() {
  const projects = useProjectRows()
  const rows = projects.data ?? []
  const reorder = useMutation({
    mutationFn: (ids: number[]) => change('PUT', '/api/admin/projects/order', { ids }),
    onSettled: () => {
      refresh(queryKeys.projectRows)
      refreshPublicPages()
    },
  })

  const move = (from: number, to: number) => reorder.mutate(moveItem(rows, from, to).map((row) => row.id))

  return (
    <>
      <PageTitle title="Projects">
        <Link className="button button-ink" to="/admin/projects/new">
          Add a project
        </Link>
      </PageTitle>
      <p>The first project is the biggest picture on your home page, so put your best work there.</p>
      <QueryStatus query={projects} />
      <ErrorMessage error={reorder.error} />
      <ol className="project-rows">
        {rows.map((row, index) => (
          <li key={row.id}>
            {row.coverUrl ? <img src={row.coverUrl} alt="" /> : <span className="no-picture">No picture</span>}
            <div>
              <h2>
                <Link to={`/admin/projects/${row.id}`}>{row.name}</Link>
                {!row.isPublished && <span className="tag tag-quiet">Draft</span>}
              </h2>
              <p>{row.tagline}</p>
              <p className="side-note">Changed {formatDateTime(row.updatedUtc)}</p>
            </div>
            <MoveButtons
              name={row.name}
              index={index}
              count={rows.length}
              disabled={reorder.isPending}
              onMove={move}
            />
          </li>
        ))}
      </ol>
      {projects.data?.length === 0 && <p>You have no projects yet.</p>}
    </>
  )
}
