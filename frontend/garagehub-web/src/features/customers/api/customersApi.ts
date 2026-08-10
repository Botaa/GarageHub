import { apiClient } from '../../../shared/api/client'
import type { CustomerInput, CustomerPage } from '../types'

type GetCustomersParams = {
  page: number
  pageSize: number
  search: string
}

export async function getCustomers(params: GetCustomersParams) {
  const response = await apiClient.get<CustomerPage>('/customers', { params })
  return response.data
}

export async function createCustomer(customer: CustomerInput) {
  const response = await apiClient.post<{ id: string }>('/customers', customer)
  return response.data
}
