import { zodResolver } from '@hookform/resolvers/zod'
import { useEffect, useState } from 'react'
import { useForm } from 'react-hook-form'
import { updateWorkOrderSchema, type UpdateWorkOrderFormValues } from '../schemas/workOrderSchema'
import { workOrderStatusLabels } from '../status'
import type { MechanicOption, UpdateWorkOrderInput, WorkOrder, WorkOrderStatus } from '../types'
import type { InventoryItem } from '../../inventory/types'

const nextStatuses: Record<WorkOrderStatus, WorkOrderStatus[]> = {
  Open: ['InRepair', 'WaitingForParts', 'Cancelled'],
  WaitingForParts: ['InRepair', 'Cancelled'],
  InRepair: ['WaitingForParts', 'ReadyForPickup', 'Cancelled'],
  ReadyForPickup: ['InRepair', 'Closed'],
  Closed: [], Cancelled: [],
}

type Props = {
  workOrder: WorkOrder
  mechanics: MechanicOption[]
  isSaving: boolean
  onClose: () => void
  onSave: (input: UpdateWorkOrderInput) => void
  onStatusChange: (status: WorkOrderStatus) => void
  inventory: InventoryItem[]
  onUseInventory: (inventoryItemId: string, quantity: number) => void
  canGenerateInvoice: boolean
  onGenerateInvoice: () => void
}

export function WorkOrderDetail({ workOrder, mechanics, isSaving, onClose, onSave, onStatusChange, inventory, onUseInventory, canGenerateInvoice, onGenerateInvoice }: Props) {
  const { register, handleSubmit, reset, formState } = useForm<UpdateWorkOrderFormValues>({ resolver: zodResolver(updateWorkOrderSchema) })
  const terminal = workOrder.status === 'Closed' || workOrder.status === 'Cancelled'
  const [inventoryItemId, setInventoryItemId] = useState('')
  const [inventoryQuantity, setInventoryQuantity] = useState('1')

  useEffect(() => reset({
    assignedMechanicId: workOrder.assignedMechanicId ?? '', reportedIssue: workOrder.reportedIssue,
    diagnosis: workOrder.diagnosis ?? '', workPerformed: workOrder.workPerformed ?? '',
    mileageAtService: workOrder.mileageAtService?.toString() ?? '', laborHours: workOrder.laborHours.toString(),
    laborRate: workOrder.laborRate.toString(), partsTotal: workOrder.partsTotal.toString(),
  }), [reset, workOrder])

  const submit = (values: UpdateWorkOrderFormValues) => onSave({
    assignedMechanicId: values.assignedMechanicId || null, reportedIssue: values.reportedIssue.trim(),
    diagnosis: values.diagnosis.trim() || null, workPerformed: values.workPerformed.trim() || null,
    mileageAtService: values.mileageAtService === '' ? null : Number(values.mileageAtService),
    laborHours: Number(values.laborHours || 0), laborRate: Number(values.laborRate || 0), partsTotal: Number(values.partsTotal || 0),
  })

  return <section className="card work-order-detail">
    <header className="detail-header">
      <div><p className="eyebrow">{workOrder.workOrderNumber}</p><h2>{workOrder.licensePlate} — {workOrder.vehicleName}</h2><p className="muted">{workOrder.customerName}</p></div>
      <div className="table-actions no-print">{canGenerateInvoice && workOrder.totalAmount > 0 && <button type="button" className="button" onClick={onGenerateInvoice}>Számla készítése</button>}<button type="button" className="button secondary" onClick={onClose}>Bezárás</button></div>
    </header>
    <div className="status-toolbar">
      <span className={`status-badge status-${workOrder.status.toLowerCase()}`}>{workOrderStatusLabels[workOrder.status]}</span>
      {nextStatuses[workOrder.status].map((status) => <button type="button" className="button compact" key={status} onClick={() => onStatusChange(status)}>{workOrderStatusLabels[status]}</button>)}
    </div>
    <form className="work-order-form" onSubmit={handleSubmit(submit)}>
      <div className="form-grid">
        <label>Szerelő<select disabled={terminal} {...register('assignedMechanicId')}><option value="">Nincs hozzárendelve</option>{mechanics.map((mechanic) => <option key={mechanic.id} value={mechanic.id}>{mechanic.name}</option>)}</select></label>
        <label>Kilométeróra<input disabled={terminal} inputMode="numeric" {...register('mileageAtService')} /><small>{formState.errors.mileageAtService?.message}</small></label>
        <label className="wide-field">Bejelentett hiba<textarea disabled={terminal} rows={2} {...register('reportedIssue')} /><small>{formState.errors.reportedIssue?.message}</small></label>
        <label className="wide-field">Diagnózis<textarea disabled={terminal} rows={3} {...register('diagnosis')} /></label>
        <label className="wide-field">Elvégzett munka<textarea disabled={terminal} rows={3} {...register('workPerformed')} /></label>
        <label>Munkaóra<input disabled={terminal} inputMode="decimal" {...register('laborHours')} /></label>
        <label>Óradíj (Ft)<input disabled={terminal} inputMode="decimal" {...register('laborRate')} /></label>
        <label>Alkatrészek összesen (Ft)<input disabled={terminal} inputMode="decimal" {...register('partsTotal')} /></label>
        <div className="amount-summary"><small>Végösszeg</small><strong>{workOrder.totalAmount.toLocaleString('hu-HU')} Ft</strong></div>
      </div>
      {!terminal && <div className="form-actions"><button type="submit" className="button" disabled={isSaving}>{isSaving ? 'Mentés…' : 'Részletek mentése'}</button></div>}
    </form>
    <div className="work-order-parts"><h3>Felhasznált alkatrészek</h3>
      {!terminal && <div className="parts-form"><select aria-label="Alkatrész" value={inventoryItemId} onChange={(event) => setInventoryItemId(event.target.value)}><option value="">Válassz készletcikket</option>{inventory.filter((item) => item.quantityOnHand > 0).map((item) => <option key={item.id} value={item.id}>{item.name} ({item.quantityOnHand} db)</option>)}</select><input aria-label="Felhasznált mennyiség" inputMode="decimal" value={inventoryQuantity} onChange={(event) => setInventoryQuantity(event.target.value)} /><button type="button" className="button" disabled={!inventoryItemId || Number(inventoryQuantity) <= 0} onClick={() => { onUseInventory(inventoryItemId, Number(inventoryQuantity)); setInventoryItemId(''); setInventoryQuantity('1') }}>Hozzáadás</button></div>}
      {workOrder.items.length === 0 ? <p className="muted">Még nincs alkatrész a munkalapon.</p> : <div className="table-scroll"><table><thead><tr><th>Alkatrész</th><th>Mennyiség</th><th>Egységár</th><th>Összesen</th></tr></thead><tbody>{workOrder.items.map((item) => <tr key={item.id}><td>{item.description}</td><td>{item.quantity}</td><td>{item.unitPrice.toLocaleString('hu-HU')} Ft</td><td>{item.totalPrice.toLocaleString('hu-HU')} Ft</td></tr>)}</tbody></table></div>}
    </div>
    <div className="history-list"><h3>Státuszelőzmény</h3>{workOrder.statusHistory.map((item) => <div key={`${item.createdAt}-${item.toStatus}`}><span>{item.fromStatus ? `${workOrderStatusLabels[item.fromStatus]} → ` : ''}{workOrderStatusLabels[item.toStatus]}</span><small>{item.changedByName}, {new Date(item.createdAt).toLocaleString('hu-HU')}</small></div>)}</div>
  </section>
}
