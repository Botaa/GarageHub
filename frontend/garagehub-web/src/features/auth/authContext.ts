import { createContext } from 'react'
import type { AuthSession } from '../../shared/auth/session'

export type AuthContextValue = {
  session: AuthSession | null
  setSession: (session: AuthSession) => void
  logout: () => Promise<void>
}

export const AuthContext = createContext<AuthContextValue | null>(null)
