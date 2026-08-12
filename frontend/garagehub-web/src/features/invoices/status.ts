import type { InvoiceStatus } from './types'
export const invoiceStatusLabels: Record<InvoiceStatus, string> = { Draft: 'Piszkozat', Issued: 'Kiállítva', Paid: 'Fizetve', Cancelled: 'Sztornózva' }
