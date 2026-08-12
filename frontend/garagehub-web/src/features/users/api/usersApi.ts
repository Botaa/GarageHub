import { apiClient } from '../../../shared/api/client'
import type { User, UserInput } from '../types'

export async function getUsers() {
  const response = await apiClient.get<User[]>('/users')
  return response.data
}

export async function createUser(user: UserInput) {
  const response = await apiClient.post<{ id: string }>('/users', user)
  return response.data
}
