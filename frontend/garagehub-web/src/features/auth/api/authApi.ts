import { apiClient } from '../../../shared/api/client'
import type { AuthSession, LoginInput } from '../types'

export async function login(input: LoginInput) {
  const response = await apiClient.post<AuthSession>('/auth/login', input)
  return response.data
}

export async function logout(refreshToken: string) {
  await apiClient.post('/auth/logout', { refreshToken })
}
