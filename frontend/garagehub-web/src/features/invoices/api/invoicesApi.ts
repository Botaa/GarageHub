import { apiClient } from '../../../shared/api/client'
import type { Invoice, InvoicePage, InvoiceStatus } from '../types'

export async function getInvoices(params: { page: number; pageSize: number; status?: InvoiceStatus; search?: string }) { const response = await apiClient.get<InvoicePage>('/invoices', { params }); return response.data }
export async function getInvoice(id: string) { const response = await apiClient.get<Invoice>(`/invoices/${id}`); return response.data }
export async function generateInvoice(workOrderId: string, vatRate = 27) { const response = await apiClient.post<{ id: string }>(`/work-orders/${workOrderId}/invoice`, { vatRate }); return response.data }
export async function changeInvoiceStatus(id: string, status: InvoiceStatus) { await apiClient.patch(`/invoices/${id}/status`, { status }) }
