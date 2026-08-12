import { Link } from 'react-router-dom'

export function UnauthorizedPage() {
  return (
    <section className="card unauthorized-card">
      <p className="eyebrow">403</p>
      <h1>Nincs jogosultságod ehhez az oldalhoz</h1>
      <p className="muted">A saját szerepkörödhöz tartozó menüpontokat továbbra is használhatod.</p>
      <Link className="button" to="/">Vissza a dashboardra</Link>
    </section>
  )
}
