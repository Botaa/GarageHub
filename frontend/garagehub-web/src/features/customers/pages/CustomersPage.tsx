import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState, type FormEvent } from 'react'
import { createCustomer, getCustomers } from '../api/customersApi'
import { CustomerForm } from '../components/CustomerForm'
import type { CustomerInput } from '../types'

const pageSize = 10

export function CustomersPage() {
  const queryClient = useQueryClient()
  const [page, setPage] = useState(1)
  const [searchInput, setSearchInput] = useState('')
  const [search, setSearch] = useState('')
  const [isFormOpen, setIsFormOpen] = useState(false)

  const customersQuery = useQuery({
    queryKey: ['customers', page, search],
    queryFn: () => getCustomers({ page, pageSize, search }),
    placeholderData: keepPreviousData,
  })

  const createMutation = useMutation({
    mutationFn: createCustomer,
    onSuccess: async () => {
      setIsFormOpen(false)
      setPage(1)
      await queryClient.invalidateQueries({ queryKey: ['customers'] })
    },
  })

  const submitSearch = (event: FormEvent) => {
    event.preventDefault()
    setPage(1)
    setSearch(searchInput.trim())
  }

  const submitCustomer = (customer: CustomerInput) => {
    createMutation.mutate(customer)
  }

  return (
    <section className="page-stack">
      <header className="page-header">
        <div>
          <p className="eyebrow">Ügyfélkezelés</p>
          <h1>Ügyfelek</h1>
          <p className="muted">Kapcsolattartási adatok és a későbbi járművek kezelése.</p>
        </div>
        <button type="button" className="button" onClick={() => setIsFormOpen(true)}>
          Új ügyfél
        </button>
      </header>

      {isFormOpen && (
        <section className="card">
          <h2>Új ügyfél</h2>
          <CustomerForm
            isSubmitting={createMutation.isPending}
            onCancel={() => setIsFormOpen(false)}
            onSubmit={submitCustomer}
          />
          {createMutation.isError && (
            <p className="error-message">Az ügyfél mentése nem sikerült. Ellenőrizd az adatokat.</p>
          )}
        </section>
      )}

      <section className="card">
        <form className="search-bar" onSubmit={submitSearch}>
          <input
            aria-label="Ügyfél keresése"
            value={searchInput}
            onChange={(event) => setSearchInput(event.target.value)}
            placeholder="Név, e-mail vagy telefonszám"
          />
          <button type="submit" className="button secondary">Keresés</button>
        </form>

        {customersQuery.isLoading && <p>Ügyfelek betöltése…</p>}
        {customersQuery.isError && (
          <p className="error-message">Az ügyféllista nem tölthető be.</p>
        )}
        {customersQuery.data && customersQuery.data.items.length === 0 && (
          <div className="empty-state">
            <h2>Még nincs megjeleníthető ügyfél</h2>
            <p>Vedd fel az első ügyfelet az „Új ügyfél” gombbal.</p>
          </div>
        )}
        {customersQuery.data && customersQuery.data.items.length > 0 && (
          <>
            <div className="table-scroll">
              <table>
                <thead>
                  <tr>
                    <th>Név</th>
                    <th>E-mail</th>
                    <th>Telefonszám</th>
                    <th>Járművek</th>
                  </tr>
                </thead>
                <tbody>
                  {customersQuery.data.items.map((customer) => (
                    <tr key={customer.id}>
                      <td>{customer.lastName} {customer.firstName}</td>
                      <td>{customer.email ?? '—'}</td>
                      <td>{customer.phoneNumber}</td>
                      <td>{customer.vehicleCount}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <footer className="pagination">
              <span>{customersQuery.data.totalCount} ügyfél</span>
              <div>
                <button
                  type="button"
                  className="button secondary"
                  disabled={page <= 1}
                  onClick={() => setPage((current) => current - 1)}
                >
                  Előző
                </button>
                <span>{page} / {Math.max(1, customersQuery.data.totalPages)}</span>
                <button
                  type="button"
                  className="button secondary"
                  disabled={page >= customersQuery.data.totalPages}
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
