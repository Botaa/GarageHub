import { apiClient } from '../../../shared/api/client'
import type { VehicleInput, VehiclePage } from '../types'

type GetVehiclesParams = {
  page: number
  pageSize: number
  search: string
  customerId?: string
}

export async function getVehicles(params: GetVehiclesParams) {
  const response = await apiClient.get<VehiclePage>('/vehicles', { params })
  return response.data
}

export async function createVehicle(vehicle: VehicleInput) {
  const response = await apiClient.post<{ id: string }>('/vehicles', vehicle)
  return response.data
}
