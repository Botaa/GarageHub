import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { changeInvoiceStatus, getInvoice, getInvoices } from '../api/invoicesApi'
import { InvoiceDetail } from '../components/InvoiceDetail'
import { invoiceStatusLabels } from '../status'
import type { InvoiceStatus } from '../types'

export function InvoicesPage() {
  const queryClient = useQueryClient(); const [params, setParams] = useSearchParams()
  const [search, setSearch] = useState(''); const [status, setStatus] = useState<InvoiceStatus | ''>('')
  const selectedId = params.get('invoice')
  const list = useQuery({ queryKey: ['invoices', search, status], queryFn: () => getInvoices({ page: 1, pageSize: 100, search: search || undefined, status: status || undefined }) })
  const detail = useQuery({ queryKey: ['invoices', selectedId], queryFn: () => getInvoice(selectedId!), enabled: Boolean(selectedId) })
  const statusMutation = useMutation({ mutationFn: (next: InvoiceStatus) => changeInvoiceStatus(selectedId!, next), onSuccess: async () => { await queryClient.invalidateQueries({ queryKey: ['invoices'] }) } })
  return <section className="page-stack"><header className="page-header"><div><p className="eyebrow">Pénzügy</p><h1>Számlák</h1><p className="muted">Munkalapokból készített belső pénzügyi összesítők.</p></div></header>
    {selectedId && detail.data && <InvoiceDetail invoice={detail.data} onClose={() => setParams({})} onStatusChange={(next) => statusMutation.mutate(next)} />}
    <section className="card no-print"><div className="invoice-filters"><input aria-label="Keresés" placeholder="Számlaszám, munkalap, ügyfél vagy rendszám…" value={search} onChange={(event) => setSearch(event.target.value)} /><select aria-label="Státusz" value={status} onChange={(event) => setStatus(event.target.value as InvoiceStatus | '')}><option value="">Minden státusz</option>{Object.entries(invoiceStatusLabels).map(([value, label]) => <option value={value} key={value}>{label}</option>)}</select></div>
      {list.isLoading && <p>Számlák betöltése…</p>}{list.isError && <p className="error-message">A számlák nem tölthetők be.</p>}{list.data?.items.length === 0 && <div className="empty-state"><h2>Még nincs számla</h2><p>Számlát egy költséggel rendelkező munkalapról készíthetsz.</p></div>}
      {list.data && list.data.items.length > 0 && <div className="table-scroll"><table><thead><tr><th>Számla</th><th>Ügyfél</th><th>Jármű</th><th>Státusz</th><th>Nettó</th><th>Bruttó</th></tr></thead><tbody>{list.data.items.map((invoice) => <tr className="clickable-row" key={invoice.id} onClick={() => setParams({ invoice: invoice.id })}><td><strong>{invoice.invoiceNumber}</strong><br /><small>{invoice.workOrderNumber}</small></td><td>{invoice.customerName}</td><td>{invoice.licensePlate}</td><td><span className={`status-badge status-${invoice.status.toLowerCase()}`}>{invoiceStatusLabels[invoice.status]}</span></td><td>{invoice.netAmount.toLocaleString('hu-HU')} Ft</td><td>{invoice.grossAmount.toLocaleString('hu-HU')} Ft</td></tr>)}</tbody></table></div>}
    </section>
  </section>
}
