import { useEffect, useMemo, useState, type ReactNode } from 'react'
import { logout as logoutRequest } from './api/authApi'
import { authChangedEvent, clearSession, getStoredSession, storeSession, type AuthSession } from '../../shared/auth/session'
import { AuthContext, type AuthContextValue } from './authContext'

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setCurrentSession] = useState<AuthSession | null>(() => getStoredSession())

  useEffect(() => {
    const syncSession = () => setCurrentSession(getStoredSession())
    window.addEventListener(authChangedEvent, syncSession)
    window.addEventListener('storage', syncSession)
    return () => {
      window.removeEventListener(authChangedEvent, syncSession)
      window.removeEventListener('storage', syncSession)
    }
  }, [])

  const value = useMemo<AuthContextValue>(() => ({
    session,
    setSession: storeSession,
    logout: async () => {
      const current = getStoredSession()
      try {
        if (current) await logoutRequest(current.refreshToken)
      } finally {
        clearSession()
      }
    },
  }), [session])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
