export function CrashPage() {
  return (
    <main className="container lone-page">
      <h1>This page has a problem</h1>
      <p>It is a mistake on my side. Reloading often helps.</p>
      <button className="button button-ink" type="button" onClick={() => location.reload()}>
        Reload the page
      </button>
    </main>
  )
}
