export type AppRole = 'Admin' | 'Manager' | 'Receptionist' | 'Mechanic'

export type AuthUser = {
  id: string
  email: string
  firstName: string
  lastName: string
  role: AppRole
}

export type AuthSession = {
  accessToken: string
  refreshToken: string
  expiresAt: string
  user: AuthUser
}

const storageKey = 'garagehub.auth'
export const authChangedEvent = 'garagehub-auth-changed'

export function getStoredSession(): AuthSession | null {
  const stored = localStorage.getItem(storageKey)
  if (!stored) return null

  try {
    return JSON.parse(stored) as AuthSession
  } catch {
    localStorage.removeItem(storageKey)
    return null
  }
}

export function storeSession(session: AuthSession) {
  localStorage.setItem(storageKey, JSON.stringify(session))
  window.dispatchEvent(new Event(authChangedEvent))
}

export function clearSession() {
  localStorage.removeItem(storageKey)
  window.dispatchEvent(new Event(authChangedEvent))
}
