import { change } from '../../api/client'
import { queryKeys, useProfile } from '../../api/queries'
import type { Profile } from '../../api/types'
import { Form } from '../../components/Form'
import { TextField } from '../../components/TextField'
import { CvEditor } from '../components/CvEditor'
import { LeaveGuard } from '../components/LeaveGuard'
import { ListEditor } from '../components/ListEditor'
import { PageTitle } from '../components/PageTitle'
import { QueryStatus } from '../components/QueryStatus'
import { SaveBar } from '../components/SaveBar'
import { useEditor } from '../hooks/useEditor'

export function ProfilePage() {
  const profile = useProfile()

  return (
    <>
      <PageTitle title="Profile" />
      <QueryStatus query={profile} />
      {profile.data && (
        <>
          <ProfileForm profile={profile.data} />
          <CvEditor hasCv={profile.data.hasCv} />
        </>
      )}
    </>
  )
}

const today = () => new Date().toLocaleDateString('sv-SE')

function ProfileForm({ profile }: { profile: Profile }) {
  const { draft, isDirty, errors, save, set, reload, bindText } = useEditor<Profile, Profile>({
    initial: profile,
    toDraft: (result) => result,
    send: (draft) => change<Profile>('PUT', '/api/admin/profile', draft),
    keyOf: () => queryKeys.profile,
    reloadKey: queryKeys.profile,
  })

  return (
    <Form error={save.error} onSubmit={() => save.mutate()}>
      <LeaveGuard when={isDirty && !save.isPending} />
      <section className="panel">
        <h2>First screen</h2>
        <TextField label="Your name" {...bindText('fullName')} />
        <TextField label="Headline" {...bindText('headline')} />
        <TextField label="Introduction" rows={4} {...bindText('intro')} />
        <TextField
          label="What you are open to"
          hint="Leave it empty when you are not looking."
          {...bindText('availability')}
        />
      </section>
      <section className="panel">
        <h2>Contact</h2>
        <TextField label="Heading" {...bindText('contactHeading')} />
        <TextField label="Text" {...bindText('contactText')} />
        <TextField
          label="Public email"
          type="email"
          hint="Everybody can see it, spam robots too. The contact form works without it."
          {...bindText('publicEmail')}
        />
        <TextField label="LinkedIn" type="url" {...bindText('linkedInUrl')} />
        <TextField label="GitHub" type="url" {...bindText('gitHubUrl')} />
      </section>
      <ListEditor
        title="How I work"
        itemName="principle"
        path="principles"
        columns={[
          { name: 'title', label: 'Title' },
          { name: 'text', label: 'Text', rows: 3 },
        ]}
        items={draft.principles}
        emptyItem={{ title: '', text: '' }}
        errors={errors}
        onChange={(principles) => set({ principles })}
      />
      <ListEditor
        title="Skills"
        itemName="group"
        path="skills"
        columns={[
          { name: 'name', label: 'Group' },
          { name: 'items', label: 'Skills', rows: 2 },
        ]}
        items={draft.skills}
        emptyItem={{ name: '', items: '' }}
        errors={errors}
        onChange={(skills) => set({ skills })}
      />
      <ListEditor
        title="Education"
        itemName="entry"
        path="education"
        columns={[
          { name: 'title', label: 'Title' },
          { name: 'text', label: 'Details', rows: 2 },
        ]}
        items={draft.education}
        emptyItem={{ title: '', text: '' }}
        errors={errors}
        onChange={(education) => set({ education })}
      />
      <ListEditor
        title="Languages"
        itemName="language"
        path="languages"
        columns={[
          { name: 'name', label: 'Language' },
          { name: 'level', label: 'Level' },
          { name: 'details', label: 'Details' },
        ]}
        items={draft.languages}
        emptyItem={{ name: '', level: '', details: '' }}
        errors={errors}
        onChange={(languages) => set({ languages })}
      />
      <ListEditor
        title="Work log"
        itemName="entry"
        path="workLog"
        columns={[
          { name: 'date', label: 'Date', type: 'date' },
          { name: 'text', label: 'What happened' },
        ]}
        items={draft.workLog}
        emptyItem={{ date: today(), text: '' }}
        errors={errors}
        onChange={(workLog) => set({ workLog })}
      />
      <SaveBar
        label="Save profile"
        isDirty={isDirty}
        save={save}
        onReload={() => void reload()}
      />
    </Form>
  )
}
