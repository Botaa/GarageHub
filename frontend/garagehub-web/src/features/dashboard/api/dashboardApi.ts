import { apiClient } from '../../../shared/api/client'
import type { Dashboard } from '../types'

export async function getDashboard() {
  const response = await apiClient.get<Dashboard>('/dashboard')
  return response.data
}

const apiBaseUrl = import.meta.env.VITE_API_URL ?? 'http://localhost:8080/api'
export const hangfireDashboardUrl = `${apiBaseUrl.replace(/\/api\/?$/, '')}/hangfire`

export async function prepareHangfireDashboard() {
  await apiClient.post('/background-jobs/dashboard-session', {}, { withCredentials: true })
}
