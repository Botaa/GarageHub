import { invoiceStatusLabels } from '../status'
import type { Invoice, InvoiceStatus } from '../types'

const nextStatuses: Record<InvoiceStatus, InvoiceStatus[]> = { Draft: ['Issued', 'Cancelled'], Issued: ['Paid', 'Cancelled'], Paid: [], Cancelled: [] }
const money = (value: number) => `${value.toLocaleString('hu-HU')} Ft`

export function InvoiceDetail({ invoice, onClose, onStatusChange }: { invoice: Invoice; onClose: () => void; onStatusChange: (status: InvoiceStatus) => void }) {
  return <section className="card invoice-document">
    <header className="invoice-heading"><div><p className="eyebrow">GarageHub pénzügyi összesítő</p><h2>{invoice.invoiceNumber}</h2><span className={`status-badge status-${invoice.status.toLowerCase()}`}>{invoiceStatusLabels[invoice.status]}</span></div><div className="no-print table-actions"><button className="button secondary" onClick={onClose}>Bezárás</button><button className="button" onClick={() => window.print()}>Nyomtatás</button></div></header>
    <div className="invoice-parties"><div><small>Ügyfél</small><strong>{invoice.customerName}</strong><span>{invoice.customerAddress ?? 'Cím nincs megadva'}</span></div><div><small>Jármű / munkalap</small><strong>{invoice.licensePlate} — {invoice.vehicleName}</strong><span>{invoice.workOrderNumber}</span></div><div><small>Létrehozva</small><strong>{new Date(invoice.createdAt).toLocaleDateString('hu-HU')}</strong><span>ÁFA: {invoice.vatRate}%</span></div></div>
    <div className="table-scroll"><table><thead><tr><th>Megnevezés</th><th>Mennyiség</th><th>Egységár</th><th>Nettó</th><th>ÁFA</th><th>Bruttó</th></tr></thead><tbody>{invoice.items.map((item) => <tr key={item.id}><td>{item.description}</td><td>{item.quantity}</td><td>{money(item.unitPrice)}</td><td>{money(item.netAmount)}</td><td>{money(item.vatAmount)}</td><td>{money(item.grossAmount)}</td></tr>)}</tbody></table></div>
    <div className="invoice-totals"><span>Nettó<strong>{money(invoice.netAmount)}</strong></span><span>ÁFA<strong>{money(invoice.vatAmount)}</strong></span><span className="invoice-grand-total">Bruttó<strong>{money(invoice.grossAmount)}</strong></span></div>
    {nextStatuses[invoice.status].length > 0 && <div className="no-print status-toolbar">{nextStatuses[invoice.status].map((status) => <button className={status === 'Cancelled' ? 'button secondary' : 'button'} key={status} onClick={() => onStatusChange(status)}>{invoiceStatusLabels[status]}</button>)}</div>}
  </section>
}
