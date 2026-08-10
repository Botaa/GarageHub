import { NavLink, Outlet } from 'react-router-dom'

const navigation = [
  ['/', 'Dashboard'],
  ['/customers', 'Ügyfelek'],
  ['/vehicles', 'Járművek'],
  ['/appointments', 'Időpontok'],
  ['/work-orders', 'Munkalapok'],
  ['/inventory', 'Készlet'],
  ['/invoices', 'Számlák'],
]

export function AppLayout() {
  return (
    <div className="app-shell">
      <aside className="sidebar">
        <strong>GarageHub</strong>
        <nav>
          {navigation.map(([to, label]) => (
            <NavLink key={to} to={to}>{label}</NavLink>
          ))}
        </nav>
      </aside>
      <main className="content">
        <Outlet />
      </main>
    </div>
  )
}
