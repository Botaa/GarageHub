import { useState } from 'react'
import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useQueryClient } from '@tanstack/react-query'
import { useAuth } from '../../features/auth/useAuth'
import { ChatWidget } from '../../features/chat/components/ChatWidget'
import type { AppRole } from '../auth/session'
import { Icon, type IconName } from '../components/Icon'

const navigation: Array<{ to: string; label: string; icon: IconName; roles?: AppRole[] }> = [
  { to: '/', label: 'Dashboard', icon: 'dashboard' },
  { to: '/customers', label: 'Ügyfelek', icon: 'users', roles: ['Admin', 'Manager', 'Receptionist'] },
  { to: '/vehicles', label: 'Járművek', icon: 'car' },
  { to: '/appointments', label: 'Időpontok', icon: 'calendar', roles: ['Admin', 'Manager', 'Receptionist'] },
  { to: '/work-orders', label: 'Munkalapok', icon: 'wrench' },
  { to: '/inventory', label: 'Készlet', icon: 'inventory' },
  { to: '/invoices', label: 'Számlák', icon: 'file', roles: ['Admin', 'Manager', 'Receptionist'] },
  { to: '/users', label: 'Felhasználók', icon: 'settings', roles: ['Admin'] },
]

const roleLabels: Record<AppRole, string> = {
  Admin: 'Adminisztrátor',
  Manager: 'Műhelyvezető',
  Receptionist: 'Recepciós',
  Mechanic: 'Szerelő',
}

export function AppLayout() {
  const { session, logout } = useAuth()
  const queryClient = useQueryClient()
  const navigate = useNavigate()
  const [menuOpen, setMenuOpen] = useState(false)
  const initials = `${session?.user.firstName?.[0] ?? ''}${session?.user.lastName?.[0] ?? ''}`

  const signOut = async () => {
    await logout()
    queryClient.clear()
    navigate('/login', { replace: true })
  }

  return (
    <div className={`app-shell ${menuOpen ? 'menu-open' : ''}`}>
      <header className="mobile-header">
        <button className="icon-button" type="button" aria-label="Menü megnyitása" onClick={() => setMenuOpen(true)}><Icon name="menu" /></button>
        <span className="brand brand--compact"><span className="brand-mark"><Icon name="wrench" /></span>GarageHub</span>
      </header>

      <button className="sidebar-backdrop" type="button" aria-label="Menü bezárása" onClick={() => setMenuOpen(false)} />
      <aside className="sidebar">
        <div className="sidebar-heading">
          <span className="brand"><span className="brand-mark"><Icon name="wrench" /></span><span>GarageHub<small>Műhelykezelő</small></span></span>
          <button className="icon-button sidebar-close" type="button" aria-label="Menü bezárása" onClick={() => setMenuOpen(false)}><Icon name="x" /></button>
        </div>

        <nav aria-label="Fő navigáció">
          <span className="nav-label">Műhely</span>
          {navigation
            .filter((item) => !item.roles || (session && item.roles.includes(session.user.role)))
            .map((item) => (
              <NavLink key={item.to} to={item.to} end={item.to === '/'} onClick={() => setMenuOpen(false)} className={({ isActive }) => isActive ? 'active' : undefined}>
                <Icon name={item.icon} /><span>{item.label}</span>
              </NavLink>
            ))}
        </nav>

        <div className="sidebar-user">
          <span className="user-avatar">{initials}</span>
          <span className="user-details"><strong>{session?.user.firstName} {session?.user.lastName}</strong><small>{session ? roleLabels[session.user.role] : ''}</small></span>
          <button className="icon-button" type="button" aria-label="Kijelentkezés" title="Kijelentkezés" onClick={signOut}><Icon name="logout" /></button>
        </div>
      </aside>
      <main className="content"><div className="content-inner"><Outlet /></div></main>
      <ChatWidget />
    </div>
  )
}
