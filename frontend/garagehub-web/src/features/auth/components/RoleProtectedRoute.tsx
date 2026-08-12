import { Navigate, Outlet } from 'react-router-dom'
import type { AppRole } from '../../../shared/auth/session'
import { useAuth } from '../useAuth'

export function RoleProtectedRoute({ allowedRoles }: { allowedRoles: AppRole[] }) {
  const { session } = useAuth()

  if (!session || !allowedRoles.includes(session.user.role)) {
    return <Navigate to="/unauthorized" replace />
  }

  return <Outlet />
}
