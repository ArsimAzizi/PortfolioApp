import { useMutation } from '@tanstack/react-query'
import { useState } from 'react'
import { change } from '../../api/client'
import { queryKeys, refresh, useMessages } from '../../api/queries'
import type { Message } from '../../api/types'
import { ErrorMessage } from '../../components/ErrorMessage'
import { formatDateTime } from '../../lib/format'
import { ConfirmButton } from '../components/ConfirmButton'
import { PageTitle } from '../components/PageTitle'
import { QueryStatus } from '../components/QueryStatus'

const replySubject = encodeURIComponent('Re: your message on my portfolio')

export function MessagesPage() {
  const [archived, setArchived] = useState(false)
  const messages = useMessages(archived)

  return (
    <>
      <PageTitle title="Messages">
        <div className="switch" role="group" aria-label="Which messages">
          <button type="button" aria-pressed={!archived} onClick={() => setArchived(false)}>
            Inbox
          </button>
          <button type="button" aria-pressed={archived} onClick={() => setArchived(true)}>
            Archive
          </button>
        </div>
      </PageTitle>
      <QueryStatus query={messages} />
      {messages.data?.length === 0 && (
        <p>
          {archived
            ? 'The archive is empty.'
            : 'No messages. When somebody writes to you from the site, it appears here.'}
        </p>
      )}
      <ul className="messages">
        {messages.data?.map((message) => (
          <MessageRow key={message.id} message={message} />
        ))}
      </ul>
    </>
  )
}

type MessageChange = { method: 'PUT' | 'DELETE'; path?: string; body?: boolean }

function MessageRow({ message }: { message: Message }) {
  const update = useMutation({
    mutationFn: ({ method, path = '', body }: MessageChange) =>
      change(method, `/api/admin/messages/${message.id}${path}`, body),
    onSettled: () => refresh(queryKeys.allMessages, queryKeys.allStats),
  })

  const setRead = (isRead: boolean) => update.mutate({ method: 'PUT', path: '/read', body: isRead })
  const setArchived = (isArchived: boolean) => update.mutate({ method: 'PUT', path: '/archived', body: isArchived })

  return (
    <li className={message.isRead ? 'message' : 'message message-new'}>
      <div className="message-head">
        <h2>
          {message.name}
          {!message.isRead && <span className="tag">New</span>}
        </h2>
        <time dateTime={message.receivedUtc}>{formatDateTime(message.receivedUtc)}</time>
      </div>
      <p className="message-body">{message.body}</p>
      <ErrorMessage error={update.error} />
      <div className="row-buttons">
        <a
          className="small-button small-button-strong"
          href={`mailto:${message.email}?subject=${replySubject}`}
          onClick={() => {
            if (!message.isRead) setRead(true)
          }}
        >
          Reply to {message.email}
        </a>
        <button
          type="button"
          className="small-button"
          disabled={update.isPending}
          onClick={() => setRead(!message.isRead)}
        >
          {message.isRead ? 'Mark as new' : 'Mark as read'}
        </button>
        <button
          type="button"
          className="small-button"
          disabled={update.isPending}
          onClick={() => setArchived(!message.isArchived)}
        >
          {message.isArchived ? 'Move to inbox' : 'Archive'}
        </button>
        <ConfirmButton
          label="Delete"
          question="Delete this message for good?"
          disabled={update.isPending}
          onConfirm={() => update.mutate({ method: 'DELETE' })}
        />
      </div>
    </li>
  )
}
