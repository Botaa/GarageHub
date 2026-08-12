import { apiClient } from '../../../shared/api/client'
import type { AppointmentInput, AppointmentPage, AppointmentStatus } from '../types'

export type GetAppointmentsParams = {
  page: number
  pageSize: number
  from?: string
  until?: string
  status?: AppointmentStatus
}

export async function getAppointments(params: GetAppointmentsParams) {
  const response = await apiClient.get<AppointmentPage>('/appointments', { params })
  return response.data
}

export async function createAppointment(appointment: AppointmentInput) {
  const response = await apiClient.post<{ id: string }>('/appointments', appointment)
  return response.data
}

export async function changeAppointmentStatus(id: string, status: AppointmentStatus) {
  await apiClient.patch(`/appointments/${id}/status`, { status })
}
