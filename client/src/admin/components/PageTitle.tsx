import type { ReactNode } from 'react'
import { usePage } from '../../hooks/usePage'

export function PageTitle({ title, children }: { title: string; children?: ReactNode }) {
  usePage(`${title}, Admin`)
  return (
    <div className="admin-title">
      <h1>{title}</h1>
      {children}
    </div>
  )
}
