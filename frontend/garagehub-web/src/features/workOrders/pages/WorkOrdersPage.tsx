import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { getAppointments } from '../../appointments/api/appointmentsApi'
import { useAuth } from '../../auth/useAuth'
import { changeWorkOrderStatus, createWorkOrder, getMechanics, getWorkOrder, getWorkOrders, updateWorkOrder } from '../api/workOrdersApi'
import { CreateWorkOrderForm } from '../components/CreateWorkOrderForm'
import { WorkOrderDetail } from '../components/WorkOrderDetail'
import { workOrderStatusLabels } from '../status'
import type { CreateWorkOrderInput, UpdateWorkOrderInput, WorkOrderStatus } from '../types'
import { addInventoryToWorkOrder, getInventory } from '../../inventory/api/inventoryApi'
import { generateInvoice } from '../../invoices/api/invoicesApi'

export function WorkOrdersPage() {
  const queryClient = useQueryClient()
  const navigate = useNavigate()
  const { session } = useAuth()
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState<WorkOrderStatus | ''>('')
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [creating, setCreating] = useState(false)
  const canCreate = session?.user.role !== 'Mechanic'
  const canGenerateInvoice = session?.user.role !== 'Mechanic'

  const listQuery = useQuery({ queryKey: ['work-orders', search, status], queryFn: () => getWorkOrders({ page: 1, pageSize: 100, search: search || undefined, status: status || undefined }) })
  const detailQuery = useQuery({ queryKey: ['work-orders', selectedId], queryFn: () => getWorkOrder(selectedId!), enabled: Boolean(selectedId) })
  const mechanicsQuery = useQuery({ queryKey: ['work-order-mechanics'], queryFn: getMechanics })
  const appointmentsQuery = useQuery({ queryKey: ['appointments', 'work-order-options'], queryFn: () => getAppointments({ page: 1, pageSize: 100, status: 'Confirmed' }), enabled: canCreate })
  const inventoryQuery = useQuery({ queryKey: ['inventory', 'work-order-options'], queryFn: () => getInventory({ page: 1, pageSize: 100 }) })

  const refresh = async (id?: string) => {
    await queryClient.invalidateQueries({ queryKey: ['work-orders'] })
    if (id) await queryClient.invalidateQueries({ queryKey: ['work-orders', id] })
  }
  const createMutation = useMutation({ mutationFn: createWorkOrder, onSuccess: async ({ id }) => { setCreating(false); setSelectedId(id); await refresh(id); await queryClient.invalidateQueries({ queryKey: ['appointments'] }) } })
  const updateMutation = useMutation({ mutationFn: (input: UpdateWorkOrderInput) => updateWorkOrder(selectedId!, input), onSuccess: () => refresh(selectedId!) })
  const statusMutation = useMutation({ mutationFn: (next: WorkOrderStatus) => changeWorkOrderStatus(selectedId!, next), onSuccess: () => refresh(selectedId!) })
  const usageMutation = useMutation({ mutationFn: ({ itemId, quantity }: { itemId: string; quantity: number }) => addInventoryToWorkOrder(selectedId!, itemId, quantity), onSuccess: async () => { await refresh(selectedId!); await queryClient.invalidateQueries({ queryKey: ['inventory'] }) } })
  const invoiceMutation = useMutation({ mutationFn: () => generateInvoice(selectedId!), onSuccess: ({ id }) => navigate(`/invoices?invoice=${id}`) })

  return <section className="page-stack">
    <header className="page-header"><div><p className="eyebrow">Szervizfolyamat</p><h1>Munkalapok</h1><p className="muted">Diagnózis, javítás, költségek és átadás egy helyen.</p></div>{canCreate && <button className="button" type="button" onClick={() => setCreating(true)}>Új munkalap</button>}</header>
    {creating && <section className="card"><h2>Munkalap nyitása időpontból</h2>{appointmentsQuery.data?.items.length === 0 ? <p className="info-message">Nincs munkalappá alakítható megerősített időpont.</p> : <CreateWorkOrderForm appointments={appointmentsQuery.data?.items ?? []} mechanics={mechanicsQuery.data ?? []} isSubmitting={createMutation.isPending} onCancel={() => setCreating(false)} onSubmit={(input: CreateWorkOrderInput) => createMutation.mutate(input)} />}{createMutation.isError && <p className="error-message">A munkalap megnyitása nem sikerült. Lehet, hogy ehhez az időponthoz már tartozik munkalap.</p>}</section>}
    {selectedId && detailQuery.data && <WorkOrderDetail workOrder={detailQuery.data} mechanics={mechanicsQuery.data ?? []} inventory={inventoryQuery.data?.items ?? []} isSaving={updateMutation.isPending || usageMutation.isPending || invoiceMutation.isPending} canGenerateInvoice={canGenerateInvoice} onClose={() => setSelectedId(null)} onSave={(input) => updateMutation.mutate(input)} onStatusChange={(next) => statusMutation.mutate(next)} onUseInventory={(itemId, quantity) => usageMutation.mutate({ itemId, quantity })} onGenerateInvoice={() => invoiceMutation.mutate()} />}
    {invoiceMutation.isError && <p className="error-message">A számla nem készíthető el. Lehet, hogy ehhez a munkalaphoz már tartozik számla.</p>}
    <section className="card">
      <div className="work-order-filters"><input aria-label="Keresés" placeholder="Munkalapszám, rendszám vagy ügyfél…" value={search} onChange={(event) => setSearch(event.target.value)} /><select aria-label="Státusz" value={status} onChange={(event) => setStatus(event.target.value as WorkOrderStatus | '')}><option value="">Minden státusz</option>{Object.entries(workOrderStatusLabels).map(([value, label]) => <option key={value} value={value}>{label}</option>)}</select></div>
      {listQuery.isLoading && <p>Munkalapok betöltése…</p>}{listQuery.isError && <p className="error-message">A munkalapok nem tölthetők be.</p>}{listQuery.data?.items.length === 0 && <div className="empty-state"><h2>Még nincs munkalap</h2><p>Nyiss egyet egy megerősített időpontból.</p></div>}
      {listQuery.data && listQuery.data.items.length > 0 && <div className="table-scroll"><table><thead><tr><th>Munkalap</th><th>Ügyfél</th><th>Jármű</th><th>Szerelő</th><th>Státusz</th><th>Összeg</th></tr></thead><tbody>{listQuery.data.items.map((item) => <tr className="clickable-row" key={item.id} onClick={() => setSelectedId(item.id)}><td><strong>{item.workOrderNumber}</strong><br /><small>{new Date(item.createdAt).toLocaleDateString('hu-HU')}</small></td><td>{item.customerName}</td><td>{item.licensePlate}<br /><small>{item.vehicleName}</small></td><td>{item.assignedMechanicName ?? 'Nincs hozzárendelve'}</td><td><span className={`status-badge status-${item.status.toLowerCase()}`}>{workOrderStatusLabels[item.status]}</span></td><td>{item.totalAmount.toLocaleString('hu-HU')} Ft</td></tr>)}</tbody></table></div>}
    </section>
  </section>
}
