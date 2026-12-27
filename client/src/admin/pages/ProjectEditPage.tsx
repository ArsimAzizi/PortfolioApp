import { useMutation } from '@tanstack/react-query'
import { useId } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { change } from '../../api/client'
import { queryClient, queryKeys, refresh, refreshPublicPages, useEditableProject } from '../../api/queries'
import type { EditableProject, ProjectDraft } from '../../api/types'
import { ErrorMessage } from '../../components/ErrorMessage'
import { Form } from '../../components/Form'
import { TextField } from '../../components/TextField'
import { ConfirmButton } from '../components/ConfirmButton'
import { LeaveGuard } from '../components/LeaveGuard'
import { ListEditor } from '../components/ListEditor'
import { PageTitle } from '../components/PageTitle'
import { PictureEditor } from '../components/PictureEditor'
import { QueryStatus } from '../components/QueryStatus'
import { SaveBar } from '../components/SaveBar'
import { useEditor } from '../hooks/useEditor'

type ProjectForm = Omit<ProjectDraft, 'technologies'> & { technologies: string }

const newProject: ProjectDraft = {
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

const toForm = (project: ProjectDraft): ProjectForm => ({ ...project, technologies: project.technologies.join(', ') })

const toProject = (form: ProjectForm): ProjectDraft => ({
  ...form,
  technologies: form.technologies
    .split(',')
    .map((technology) => technology.trim())
    .filter(Boolean),
})

export function ProjectEditPage() {
  const params = useParams()
  const id = params.id ? Number(params.id) : null
  const project = useEditableProject(id)

  if (id === null) return <ProjectEditor />
  if (!project.data) {
    return (
      <>
        <PageTitle title="Project" />
        <QueryStatus query={project} />
      </>
    )
  }
  return <ProjectEditor key={project.data.id} existing={project.data} />
}

function ProjectEditor({ existing }: { existing?: EditableProject }) {
  const navigate = useNavigate()
  const accentId = useId()
  const { saved, draft, isDirty, errors, save, set, replace, reload, bindText } = useEditor<EditableProject, ProjectForm>({
    initial: toForm(existing ?? newProject),
    toDraft: toForm,
    send: (form) =>
      existing
        ? change('PUT', `/api/admin/projects/${existing.id}`, toProject(form))
        : change('POST', '/api/admin/projects', toProject(form)),
    keyOf: (project) => queryKeys.editableProject(project.id),
    reloadKey: existing && queryKeys.editableProject(existing.id),
    onSaved: () => refresh(queryKeys.projectRows),
  })
  const remove = useMutation({
    mutationFn: (id: number) => change('DELETE', `/api/admin/projects/${id}`),
    onSuccess: async () => {
      replace(saved)
      await queryClient.invalidateQueries({ queryKey: queryKeys.projectRows })
      refreshPublicPages()
      void navigate('/admin/projects')
    },
  })

  function submit() {
    save.mutate(undefined, {
      onSuccess: (result) => {
        if (!existing) void navigate(`/admin/projects/${result.id}`, { replace: true })
      },
    })
  }

  return (
    <>
      <LeaveGuard when={isDirty && !save.isPending && !remove.isPending} />
      <PageTitle title={existing ? saved.name : 'New project'}>
        {existing && <Link to={`/projects/${saved.slug}`}>View the page</Link>}
      </PageTitle>
      <Form error={save.error} onSubmit={submit}>
        <section className="panel">
          <h2>What it is</h2>
          <TextField label="Name" {...bindText('name')} />
          <TextField
            label="Page address"
            hint={
              existing
                ? `The page is at /projects/${saved.slug}. Changing this breaks links that people already have.`
                : 'Leave this empty to make it from the name.'
            }
            {...bindText('slug')}
          />
          <TextField label="One line that says what it is" {...bindText('tagline')} />
          <TextField
            label="Summary"
            hint="Who uses it, and what it does for them."
            rows={5}
            {...bindText('summary')}
          />
        </section>
        <section className="panel">
          <h2>Facts</h2>
          <TextField label="When" {...bindText('period')} />
          <TextField label="Size" hint="Only numbers you can prove when somebody asks." {...bindText('size')} />
          <TextField label="Built with" hint="Separate with commas." {...bindText('technologies')} />
          <TextField label="Link to the code" type="url" {...bindText('repoUrl')} />
          <TextField label="If the code is private, say why" {...bindText('codeNote')} />
          <TextField label="Link to the running app" type="url" {...bindText('liveUrl')} />
          <div className="field">
            <label htmlFor={accentId}>Colour behind its pictures</label>
            <input
              id={accentId}
              type="color"
              value={draft.accent}
              onChange={(e) => set({ accent: e.target.value.toUpperCase() })}
            />
            <p className="field-hint">Use a light colour. Dark text is written on it.</p>
          </div>
        </section>
        <ListEditor
          title="What is worth a look"
          itemName="highlight"
          path="highlights"
          columns={[
            { name: 'title', label: 'Title' },
            { name: 'text', label: 'Text', rows: 3 },
          ]}
          items={draft.highlights}
          emptyItem={{ title: '', text: '' }}
          errors={errors}
          onChange={(highlights) => set({ highlights })}
        />
        <ListEditor
          title="How the solution is split"
          itemName="part"
          path="layers"
          columns={[
            { name: 'name', label: 'Name' },
            { name: 'role', label: 'What it does' },
          ]}
          items={draft.layers}
          emptyItem={{ name: '', role: '' }}
          errors={errors}
          onChange={(layers) => set({ layers })}
        />
        <label className="check check-big">
          <input
            type="checkbox"
            checked={draft.isPublished}
            onChange={(e) => set({ isPublished: e.target.checked })}
          />
          Show this project to visitors
        </label>
        <SaveBar
          label="Save project"
          isDirty={isDirty}
          save={save}
          onReload={() => void reload()}
        />
      </Form>
      {existing && (
        <>
          <PictureEditor projectId={existing.id} pictures={existing.images} />
          <section className="panel">
            <h2>Delete</h2>
            <p>
              This deletes the project and its pictures. It cannot be undone. To hide it instead, save it as not shown.
            </p>
            <ErrorMessage error={remove.error} />
            <ConfirmButton
              label="Delete project"
              question={`Delete ${saved.name} for good?`}
              disabled={remove.isPending}
              onConfirm={() => remove.mutate(existing.id)}
            />
          </section>
        </>
      )}
    </>
  )
}
