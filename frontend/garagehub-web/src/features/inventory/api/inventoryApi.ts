import { apiClient } from '../../../shared/api/client'
import type { InventoryItemInput, InventoryPage, StockMovement, StockMovementInput, Supplier, SupplierInput, UpdateInventoryItemInput } from '../types'

export async function getInventory(params: { page: number; pageSize: number; search?: string; lowStockOnly?: boolean; supplierId?: string }) {
  const response = await apiClient.get<InventoryPage>('/inventory-items', { params }); return response.data
}
export async function createInventoryItem(input: InventoryItemInput) { const response = await apiClient.post<{ id: string }>('/inventory-items', input); return response.data }
export async function updateInventoryItem(id: string, input: UpdateInventoryItemInput) { await apiClient.put(`/inventory-items/${id}`, input) }
export async function getStockMovements(id: string) { const response = await apiClient.get<StockMovement[]>(`/inventory-items/${id}/stock-movements`); return response.data }
export async function addStockMovement(id: string, input: StockMovementInput) { await apiClient.post(`/inventory-items/${id}/stock-movements`, input) }
export async function getSuppliers() { const response = await apiClient.get<Supplier[]>('/suppliers'); return response.data }
export async function createSupplier(input: SupplierInput) { const response = await apiClient.post<{ id: string }>('/suppliers', input); return response.data }
export async function addInventoryToWorkOrder(workOrderId: string, inventoryItemId: string, quantity: number) { await apiClient.post(`/work-orders/${workOrderId}/items`, { inventoryItemId, quantity }) }
