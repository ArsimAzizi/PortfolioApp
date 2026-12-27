import { ErrorMessage } from '../../components/ErrorMessage'

type QueryStatusProps = { query: { isPending: boolean; error: Error | null; refetch: () => unknown } }

export function QueryStatus({ query }: QueryStatusProps) {
  if (query.error) {
    return (
      <div className="query-error">
        <ErrorMessage error={query.error} />
        <button type="button" className="small-button" onClick={() => void query.refetch()}>
          Try again
        </button>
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
