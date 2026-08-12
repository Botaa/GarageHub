import axios from 'axios'
import { clearSession, getStoredSession, storeSession, type AuthSession } from '../auth/session'

const baseURL = import.meta.env.VITE_API_URL ?? 'http://localhost:8080/api'

export const apiClient = axios.create({
  baseURL,
  headers: {
    'Content-Type': 'application/json',
  },
})

apiClient.interceptors.request.use((config) => {
  const session = getStoredSession()
  if (session) config.headers.Authorization = `Bearer ${session.accessToken}`
  return config
})

let refreshPromise: Promise<AuthSession> | null = null

apiClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const request = error.config
    const session = getStoredSession()
    const isAuthRequest = request?.url?.includes('/auth/')

    if (error.response?.status !== 401 || !session || request?._retry || isAuthRequest) {
      return Promise.reject(error)
    }

    request._retry = true
    refreshPromise ??= axios
      .post<AuthSession>(`${baseURL}/auth/refresh`, { refreshToken: session.refreshToken })
      .then((response) => {
        storeSession(response.data)
        return response.data
      })
      .finally(() => {
        refreshPromise = null
      })

    try {
      const refreshed = await refreshPromise
      request.headers.Authorization = `Bearer ${refreshed.accessToken}`
      return apiClient(request)
    } catch (refreshError) {
      clearSession()
      if (window.location.pathname !== '/login') window.location.assign('/login')
      return Promise.reject(refreshError)
    }
  },
)
