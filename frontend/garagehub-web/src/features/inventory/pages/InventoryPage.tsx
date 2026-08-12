import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { useAuth } from '../../auth/useAuth'
import { addStockMovement, createInventoryItem, createSupplier, getInventory, getStockMovements, getSuppliers, updateInventoryItem } from '../api/inventoryApi'
import { InventoryItemForm, MovementForm, SupplierForm } from '../components/InventoryForms'
import type { InventoryItemInput, StockMovementInput, SupplierInput } from '../types'

const movementLabels: Record<string, string> = { Purchase: 'Bevételezés', Usage: 'Felhasználás', Correction: 'Korrekció', Return: 'Visszavétel' }

export function InventoryPage() {
  const { session } = useAuth(); const queryClient = useQueryClient()
  const [search, setSearch] = useState(''); const [lowOnly, setLowOnly] = useState(false)
  const [itemForm, setItemForm] = useState(false); const [supplierForm, setSupplierForm] = useState(false)
  const [selectedId, setSelectedId] = useState<string | null>(null); const [editing, setEditing] = useState(false)
  const canManage = session?.user.role === 'Admin' || session?.user.role === 'Manager'
  const inventory = useQuery({ queryKey: ['inventory', search, lowOnly], queryFn: () => getInventory({ page: 1, pageSize: 100, search: search || undefined, lowStockOnly: lowOnly }) })
  const suppliers = useQuery({ queryKey: ['suppliers'], queryFn: getSuppliers })
  const movements = useQuery({ queryKey: ['inventory-movements', selectedId], queryFn: () => getStockMovements(selectedId!), enabled: Boolean(selectedId) })
  const selected = inventory.data?.items.find((item) => item.id === selectedId)
  const refresh = async () => { await queryClient.invalidateQueries({ queryKey: ['inventory'] }); await queryClient.invalidateQueries({ queryKey: ['inventory-movements'] }) }
  const createItem = useMutation({ mutationFn: createInventoryItem, onSuccess: async () => { setItemForm(false); await refresh() } })
  const createSupplierMutation = useMutation({ mutationFn: createSupplier, onSuccess: async () => { setSupplierForm(false); await queryClient.invalidateQueries({ queryKey: ['suppliers'] }) } })
  const movement = useMutation({ mutationFn: (input: StockMovementInput) => addStockMovement(selectedId!, input), onSuccess: refresh })
  const updateItem = useMutation({ mutationFn: (input: InventoryItemInput) => updateInventoryItem(selectedId!, { supplierId: input.supplierId, name: input.name, partNumber: input.partNumber, category: input.category, purchasePrice: input.purchasePrice, sellingPrice: input.sellingPrice, minimumQuantity: input.minimumQuantity, location: input.location }), onSuccess: async () => { setEditing(false); await refresh() } })

  return <section className="page-stack">
    <header className="page-header"><div><p className="eyebrow">Raktár</p><h1>Készlet</h1><p className="muted">Alkatrészek, beszállítók és teljes készletmozgás-napló.</p></div>{canManage && <div className="table-actions"><button className="button secondary" onClick={() => setSupplierForm(true)}>Új beszállító</button><button className="button" onClick={() => setItemForm(true)}>Új alkatrész</button></div>}</header>
    {supplierForm && <section className="card"><h2>Új beszállító</h2><SupplierForm pending={createSupplierMutation.isPending} onCancel={() => setSupplierForm(false)} onSubmit={(input: SupplierInput) => createSupplierMutation.mutate(input)} /></section>}
    {itemForm && <section className="card"><h2>Új alkatrész</h2><InventoryItemForm suppliers={suppliers.data ?? []} pending={createItem.isPending} onCancel={() => setItemForm(false)} onSubmit={(input: InventoryItemInput) => createItem.mutate(input)} />{createItem.isError && <p className="error-message">Az alkatrész mentése nem sikerült. Ellenőrizd a cikkszámot és az árakat.</p>}</section>}
    {selected && <section className="card inventory-detail"><div className="detail-header"><div><p className="eyebrow">{selected.partNumber ?? 'Nincs cikkszám'}</p><h2>{selected.name}</h2><p className="muted">Készlet: {selected.quantityOnHand} · Minimum: {selected.minimumQuantity} · Hely: {selected.location ?? '—'}</p></div><div className="table-actions">{canManage && <button className="button" onClick={() => setEditing(true)}>Szerkesztés</button>}<button className="button secondary" onClick={() => { setSelectedId(null); setEditing(false) }}>Bezárás</button></div></div>
      {editing && <InventoryItemForm suppliers={suppliers.data ?? []} initial={selected} pending={updateItem.isPending} onCancel={() => setEditing(false)} onSubmit={(input) => updateItem.mutate(input)} />}
      {canManage && <MovementForm pending={movement.isPending} onSubmit={(input) => movement.mutate(input)} />}{movement.isError && <p className="error-message">A készletmozgás nem rögzíthető. A készlet nem mehet nulla alá.</p>}
      <h3>Mozgásnapló</h3>{movements.isLoading && <p>Betöltés…</p>}{movements.data?.length === 0 && <p className="muted">Még nincs készletmozgás.</p>}{movements.data && movements.data.length > 0 && <div className="table-scroll"><table><thead><tr><th>Dátum</th><th>Típus</th><th>Mennyiség</th><th>Indok</th><th>Rögzítette</th></tr></thead><tbody>{movements.data.map((entry) => <tr key={entry.id}><td>{new Date(entry.createdAt).toLocaleString('hu-HU')}</td><td>{movementLabels[entry.type]}</td><td className={entry.type === 'Usage' || (entry.type === 'Correction' && entry.quantity < 0) ? 'stock-negative' : 'stock-positive'}>{entry.type === 'Usage' ? '-' : entry.quantity > 0 ? '+' : ''}{entry.quantity}</td><td>{entry.reason ?? '—'}</td><td>{entry.createdByName}</td></tr>)}</tbody></table></div>}
    </section>}
    <section className="card"><div className="inventory-filters"><input aria-label="Keresés" placeholder="Név, cikkszám vagy kategória…" value={search} onChange={(e) => setSearch(e.target.value)} /><label><input type="checkbox" checked={lowOnly} onChange={(e) => setLowOnly(e.target.checked)} /> Csak minimumkészleten</label></div>
      {inventory.isLoading && <p>Készlet betöltése…</p>}{inventory.isError && <p className="error-message">A készlet nem tölthető be.</p>}{inventory.data?.items.length === 0 && <div className="empty-state"><h2>Nincs megjeleníthető alkatrész</h2></div>}
      {inventory.data && inventory.data.items.length > 0 && <div className="table-scroll"><table><thead><tr><th>Alkatrész</th><th>Kategória</th><th>Beszállító</th><th>Készlet</th><th>Eladási ár</th><th>Hely</th></tr></thead><tbody>{inventory.data.items.map((item) => <tr className="clickable-row" key={item.id} onClick={() => setSelectedId(item.id)}><td><strong>{item.name}</strong><br /><small>{item.partNumber ?? '—'}</small></td><td>{item.category ?? '—'}</td><td>{item.supplierName ?? '—'}</td><td><span className={item.isLowStock ? 'low-stock' : ''}>{item.quantityOnHand} / {item.minimumQuantity}</span>{item.isLowStock && <small className="low-stock-label">Minimumkészlet</small>}</td><td>{item.sellingPrice.toLocaleString('hu-HU')} Ft</td><td>{item.location ?? '—'}</td></tr>)}</tbody></table></div>}
    </section>
  </section>
}
