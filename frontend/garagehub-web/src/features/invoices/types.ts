export type InvoiceStatus = 'Draft' | 'Issued' | 'Paid' | 'Cancelled'
export type InvoiceItem = { id: string; description: string; quantity: number; unitPrice: number; netAmount: number; vatAmount: number; grossAmount: number }
export type Invoice = {
  id: string; invoiceNumber: string; workOrderId: string; workOrderNumber: string; customerId: string; customerName: string
  customerAddress: string | null; licensePlate: string; vehicleName: string; status: InvoiceStatus; netAmount: number
  vatRate: number; vatAmount: number; grossAmount: number; issuedAt: string | null; paidAt: string | null; createdAt: string; items: InvoiceItem[]
}
export type InvoicePage = { items: Invoice[]; page: number; pageSize: number; totalCount: number; totalPages: number }
