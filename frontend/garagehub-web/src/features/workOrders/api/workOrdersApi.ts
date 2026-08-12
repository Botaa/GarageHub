import { apiClient } from '../../../shared/api/client'
import type { CreateWorkOrderInput, MechanicOption, UpdateWorkOrderInput, WorkOrder, WorkOrderPage, WorkOrderStatus } from '../types'

export async function getWorkOrders(params: { page: number; pageSize: number; status?: WorkOrderStatus; mechanicId?: string; search?: string }) {
  const response = await apiClient.get<WorkOrderPage>('/work-orders', { params })
  return response.data
}

export async function getWorkOrder(id: string) {
  const response = await apiClient.get<WorkOrder>(`/work-orders/${id}`)
  return response.data
}

export async function getMechanics() {
  const response = await apiClient.get<MechanicOption[]>('/work-orders/mechanics')
  return response.data
}

export async function createWorkOrder(input: CreateWorkOrderInput) {
  const response = await apiClient.post<{ id: string }>('/work-orders', input)
  return response.data
}

export async function updateWorkOrder(id: string, input: UpdateWorkOrderInput) {
  await apiClient.put(`/work-orders/${id}`, input)
}

export async function changeWorkOrderStatus(id: string, status: WorkOrderStatus) {
  await apiClient.patch(`/work-orders/${id}/status`, { status })
}
