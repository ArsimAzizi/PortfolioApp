export function LoadingPage({ error, retry }: { error: Error | null; retry: () => unknown }) {
  if (!error) return <div className="loading" role="status" aria-label="Loading" />
  return (
    <main className="container lone-page">
      <h1>The page did not load</h1>
      <p>{error.message}</p>
      <button className="button button-ink" type="button" onClick={() => void retry()}>
        Try again
      </button>
    </main>
  )
}
