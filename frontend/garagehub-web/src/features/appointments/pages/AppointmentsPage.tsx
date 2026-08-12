import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { getCustomers } from '../../customers/api/customersApi'
import { getVehicles } from '../../vehicles/api/vehiclesApi'
import { changeAppointmentStatus, createAppointment, getAppointments } from '../api/appointmentsApi'
import { AppointmentForm } from '../components/AppointmentForm'
import type { AppointmentInput, AppointmentStatus } from '../types'

const statusLabels: Record<AppointmentStatus, string> = {
  Requested: 'Kérés',
  Confirmed: 'Megerősítve',
  Cancelled: 'Lemondva',
  Completed: 'Teljesítve',
}

function dateInput(daysFromToday: number) {
  const date = new Date()
  date.setDate(date.getDate() + daysFromToday)
  return date.toISOString().slice(0, 10)
}

export function AppointmentsPage() {
  const queryClient = useQueryClient()
  const [isFormOpen, setIsFormOpen] = useState(false)
  const [from, setFrom] = useState(dateInput(0))
  const [until, setUntil] = useState(dateInput(7))
  const [status, setStatus] = useState<AppointmentStatus | ''>('')

  const customersQuery = useQuery({
    queryKey: ['customers', 'appointment-options'],
    queryFn: () => getCustomers({ page: 1, pageSize: 100, search: '' }),
  })
  const vehiclesQuery = useQuery({
    queryKey: ['vehicles', 'appointment-options'],
    queryFn: () => getVehicles({ page: 1, pageSize: 100, search: '' }),
  })
  const appointmentsQuery = useQuery({
    queryKey: ['appointments', from, until, status],
    queryFn: () => getAppointments({
      page: 1,
      pageSize: 100,
      from: from ? new Date(`${from}T00:00:00`).toISOString() : undefined,
      until: until ? new Date(`${until}T00:00:00`).toISOString() : undefined,
      status: status || undefined,
    }),
  })

  const createMutation = useMutation({
    mutationFn: createAppointment,
    onSuccess: async () => {
      setIsFormOpen(false)
      await queryClient.invalidateQueries({ queryKey: ['appointments'] })
    },
  })
  const statusMutation = useMutation({
    mutationFn: ({ id, nextStatus }: { id: string; nextStatus: AppointmentStatus }) =>
      changeAppointmentStatus(id, nextStatus),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['appointments'] }),
  })

  const customers = customersQuery.data?.items ?? []
  const vehicles = vehiclesQuery.data?.items ?? []
  const canCreate = customers.length > 0 && vehicles.length > 0

  const changeStatus = (id: string, nextStatus: AppointmentStatus) =>
    statusMutation.mutate({ id, nextStatus })

  return (
    <section className="page-stack">
      <header className="page-header">
        <div>
          <p className="eyebrow">Műhelytervezés</p>
          <h1>Időpontok</h1>
          <p className="muted">Beérkező szervizigények és napi időpontok kezelése.</p>
        </div>
        <button type="button" className="button" disabled={!canCreate} onClick={() => setIsFormOpen(true)}>
          Új időpont
        </button>
      </header>

      {!customersQuery.isLoading && !vehiclesQuery.isLoading && !canCreate && (
        <p className="info-message">Időpont felvételéhez legalább egy ügyfél és egy aktív jármű szükséges.</p>
      )}

      {isFormOpen && (
        <section className="card">
          <h2>Új időpont</h2>
          <AppointmentForm
            customers={customers}
            vehicles={vehicles}
            isSubmitting={createMutation.isPending}
            onCancel={() => setIsFormOpen(false)}
            onSubmit={(appointment: AppointmentInput) => createMutation.mutate(appointment)}
          />
          {createMutation.isError && <p className="error-message">Az időpont mentése nem sikerült.</p>}
        </section>
      )}

      <section className="card">
        <div className="appointment-filters">
          <label>
            Ettől
            <input type="date" value={from} onChange={(event) => setFrom(event.target.value)} />
          </label>
          <label>
            Eddig
            <input type="date" value={until} onChange={(event) => setUntil(event.target.value)} />
          </label>
          <label>
            Státusz
            <select value={status} onChange={(event) => setStatus(event.target.value as AppointmentStatus | '')}>
              <option value="">Minden státusz</option>
              {Object.entries(statusLabels).map(([value, label]) => (
                <option key={value} value={value}>{label}</option>
              ))}
            </select>
          </label>
        </div>

        {appointmentsQuery.isLoading && <p>Időpontok betöltése…</p>}
        {appointmentsQuery.isError && <p className="error-message">Az időpontok nem tölthetők be.</p>}
        {appointmentsQuery.data?.items.length === 0 && (
          <div className="empty-state"><h2>Nincs időpont a kiválasztott időszakban</h2></div>
        )}
        {appointmentsQuery.data && appointmentsQuery.data.items.length > 0 && (
          <div className="table-scroll">
            <table>
              <thead>
                <tr>
                  <th>Időpont</th>
                  <th>Ügyfél</th>
                  <th>Jármű</th>
                  <th>Hibaleírás</th>
                  <th>Státusz</th>
                  <th>Műveletek</th>
                </tr>
              </thead>
              <tbody>
                {appointmentsQuery.data.items.map((appointment) => (
                  <tr key={appointment.id}>
                    <td>{new Date(appointment.scheduledStart).toLocaleString('hu-HU')}</td>
                    <td>{appointment.customerName}</td>
                    <td>{appointment.licensePlate}<br /><small>{appointment.vehicleName}</small></td>
                    <td>{appointment.problemDescription}</td>
                    <td><span className={`status-badge status-${appointment.status.toLowerCase()}`}>
                      {statusLabels[appointment.status]}
                    </span></td>
                    <td><div className="table-actions">
                      {appointment.status === 'Requested' && (
                        <button className="button compact" onClick={() => changeStatus(appointment.id, 'Confirmed')}>Megerősítés</button>
                      )}
                      {appointment.status === 'Confirmed' && (
                        <button className="button compact" onClick={() => changeStatus(appointment.id, 'Completed')}>Teljesítés</button>
                      )}
                      {(appointment.status === 'Requested' || appointment.status === 'Confirmed') && (
                        <button className="button secondary compact" onClick={() => changeStatus(appointment.id, 'Cancelled')}>Lemondás</button>
                      )}
                    </div></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </section>
  )
}
