import { ErrorMessage } from '../../components/ErrorMessage'
import { SmallButton } from './SmallButton'

type QueryStatusProps = { query: { isPending: boolean; error: Error | null; refetch: () => unknown } }

export function QueryStatus({ query }: QueryStatusProps) {
  if (query.error) {
    return (
      <div className="query-error">
        <ErrorMessage error={query.error} />
        <SmallButton onClick={() => void query.refetch()}>
          Try again
        </SmallButton>
      </div>
    )
  }
  if (!query.isPending) return null
  return (
    <p className="query-loading" role="status">
      Loading…
    </p>
  )
}
