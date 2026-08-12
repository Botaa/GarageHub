import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState, type FormEvent } from 'react'
import { getCustomers } from '../../customers/api/customersApi'
import { createVehicle, getVehicles } from '../api/vehiclesApi'
import { VehicleForm } from '../components/VehicleForm'
import type { VehicleInput } from '../types'
import { useAuth } from '../../auth/useAuth'

const pageSize = 10

export function VehiclesPage() {
  const { session } = useAuth()
  const canWrite = session?.user.role !== 'Mechanic'
  const queryClient = useQueryClient()
  const [page, setPage] = useState(1)
  const [searchInput, setSearchInput] = useState('')
  const [search, setSearch] = useState('')
  const [customerId, setCustomerId] = useState('')
  const [isFormOpen, setIsFormOpen] = useState(false)

  const customersQuery = useQuery({
    queryKey: ['customers', 'vehicle-options'],
    queryFn: () => getCustomers({ page: 1, pageSize: 100, search: '' }),
    enabled: canWrite,
  })

  const vehiclesQuery = useQuery({
    queryKey: ['vehicles', page, search, customerId],
    queryFn: () => getVehicles({
      page,
      pageSize,
      search,
      customerId: customerId || undefined,
    }),
    placeholderData: keepPreviousData,
  })

  const createMutation = useMutation({
    mutationFn: createVehicle,
    onSuccess: async () => {
      setIsFormOpen(false)
      setPage(1)
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: ['vehicles'] }),
        queryClient.invalidateQueries({ queryKey: ['customers'] }),
      ])
    },
  })

  const submitSearch = (event: FormEvent) => {
    event.preventDefault()
    setPage(1)
    setSearch(searchInput.trim())
  }

  const customers = customersQuery.data?.items ?? []

  return (
    <section className="page-stack">
      <header className="page-header">
        <div>
          <p className="eyebrow">Járműkezelés</p>
          <h1>Járművek</h1>
          <p className="muted">Ügyfelekhez rendelt autók és alapvető szervizadatok.</p>
        </div>
        {canWrite && (
          <button
            type="button"
            className="button"
            disabled={customersQuery.isLoading || customers.length === 0}
            onClick={() => setIsFormOpen(true)}
          >
            Új jármű
          </button>
        )}
      </header>

      {canWrite && !customersQuery.isLoading && customers.length === 0 && (
        <p className="info-message">Jármű felvételéhez előbb hozz létre legalább egy ügyfelet.</p>
      )}

      {isFormOpen && (
        <section className="card">
          <h2>Új jármű</h2>
          <VehicleForm
            customers={customers}
            isSubmitting={createMutation.isPending}
            onCancel={() => setIsFormOpen(false)}
            onSubmit={(vehicle: VehicleInput) => createMutation.mutate(vehicle)}
          />
          {createMutation.isError && (
            <p className="error-message">
              A jármű mentése nem sikerült. Ellenőrizd az adatokat és a rendszámot.
            </p>
          )}
        </section>
      )}

      <section className="card">
        <form className="search-bar vehicle-filters" onSubmit={submitSearch}>
          <input
            aria-label="Jármű keresése"
            value={searchInput}
            onChange={(event) => setSearchInput(event.target.value)}
            placeholder="Rendszám, VIN, márka, modell vagy ügyfél"
          />
          <select
            aria-label="Szűrés ügyfélre"
            value={customerId}
            onChange={(event) => {
              setCustomerId(event.target.value)
              setPage(1)
            }}
          >
            <option value="">Minden ügyfél</option>
            {customers.map((customer) => (
              <option key={customer.id} value={customer.id}>
                {customer.lastName} {customer.firstName}
              </option>
            ))}
          </select>
          <button type="submit" className="button secondary">Keresés</button>
        </form>

        {vehiclesQuery.isLoading && <p>Járművek betöltése…</p>}
        {vehiclesQuery.isError && <p className="error-message">A járműlista nem tölthető be.</p>}
        {vehiclesQuery.data && vehiclesQuery.data.items.length === 0 && (
          <div className="empty-state">
            <h2>Még nincs megjeleníthető jármű</h2>
            <p>Vedd fel az első autót az „Új jármű” gombbal.</p>
          </div>
        )}
        {vehiclesQuery.data && vehiclesQuery.data.items.length > 0 && (
          <>
            <div className="table-scroll">
              <table>
                <thead>
                  <tr>
                    <th>Rendszám</th>
                    <th>Jármű</th>
                    <th>Tulajdonos</th>
                    <th>Évjárat</th>
                    <th>Kilométer</th>
                    <th>Üzemanyag</th>
                  </tr>
                </thead>
                <tbody>
                  {vehiclesQuery.data.items.map((vehicle) => (
                    <tr key={vehicle.id}>
                      <td><strong>{vehicle.licensePlate}</strong></td>
                      <td>{vehicle.make} {vehicle.model}</td>
                      <td>{vehicle.customerName}</td>
                      <td>{vehicle.year ?? '—'}</td>
                      <td>{vehicle.mileage.toLocaleString('hu-HU')} km</td>
                      <td>{vehicle.fuelType ?? '—'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <footer className="pagination">
              <span>{vehiclesQuery.data.totalCount} jármű</span>
              <div>
                <button
                  type="button"
                  className="button secondary"
                  disabled={page <= 1}
                  onClick={() => setPage((current) => current - 1)}
                >
                  Előző
                </button>
                <span>{page} / {Math.max(1, vehiclesQuery.data.totalPages)}</span>
                <button
                  type="button"
                  className="button secondary"
                  disabled={page >= vehiclesQuery.data.totalPages}
                  onClick={() => setPage((current) => current + 1)}
                >
                  Következő
                </button>
              </div>
            </footer>
          </>
        )}
      </section>
    </section>
  )
}
