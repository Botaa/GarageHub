import { zodResolver } from '@hookform/resolvers/zod'
import { useEffect } from 'react'
import { useForm } from 'react-hook-form'
import type { Customer } from '../../customers/types'
import type { Vehicle } from '../../vehicles/types'
import { appointmentSchema, type AppointmentFormValues } from '../schemas/appointmentSchema'
import type { AppointmentInput } from '../types'

type AppointmentFormProps = {
  customers: Customer[]
  vehicles: Vehicle[]
  isSubmitting: boolean
  onCancel: () => void
  onSubmit: (appointment: AppointmentInput) => void
}

function defaultStart() {
  const date = new Date(Date.now() + 24 * 60 * 60 * 1000)
  date.setMinutes(0, 0, 0)
  const offset = date.getTimezoneOffset() * 60_000
  return new Date(date.getTime() - offset).toISOString().slice(0, 16)
}

export function AppointmentForm({ customers, vehicles, isSubmitting, onCancel, onSubmit }: AppointmentFormProps) {
  const { register, handleSubmit, formState, watch, setValue } = useForm<AppointmentFormValues>({
    resolver: zodResolver(appointmentSchema),
    defaultValues: {
      customerId: '',
      vehicleId: '',
      scheduledStart: defaultStart(),
      estimatedDurationMinutes: '60',
      problemDescription: '',
      notes: '',
    },
  })
  const customerId = watch('customerId')
  const matchingVehicles = vehicles.filter((vehicle) => vehicle.customerId === customerId)

  useEffect(() => setValue('vehicleId', ''), [customerId, setValue])

  const submit = (values: AppointmentFormValues) => onSubmit({
    customerId: values.customerId,
    vehicleId: values.vehicleId,
    scheduledStart: new Date(values.scheduledStart).toISOString(),
    estimatedDurationMinutes: Number(values.estimatedDurationMinutes),
    problemDescription: values.problemDescription.trim(),
    notes: values.notes.trim() || null,
  })

  return (
    <form className="appointment-form" onSubmit={handleSubmit(submit)}>
      <div className="form-grid">
        <label>
          Ügyfél
          <select autoFocus {...register('customerId')}>
            <option value="">Válassz ügyfelet</option>
            {customers.map((customer) => (
              <option key={customer.id} value={customer.id}>
                {customer.lastName} {customer.firstName}
              </option>
            ))}
          </select>
          <small>{formState.errors.customerId?.message}</small>
        </label>
        <label>
          Jármű
          <select {...register('vehicleId')} disabled={!customerId}>
            <option value="">Válassz járművet</option>
            {matchingVehicles.map((vehicle) => (
              <option key={vehicle.id} value={vehicle.id}>
                {vehicle.licensePlate} — {vehicle.make} {vehicle.model}
              </option>
            ))}
          </select>
          <small>{formState.errors.vehicleId?.message}</small>
        </label>
        <label>
          Kezdés
          <input type="datetime-local" {...register('scheduledStart')} />
          <small>{formState.errors.scheduledStart?.message}</small>
        </label>
        <label>
          Becsült időtartam (perc)
          <input inputMode="numeric" {...register('estimatedDurationMinutes')} />
          <small>{formState.errors.estimatedDurationMinutes?.message}</small>
        </label>
        <label className="wide-field">
          Hibaleírás
          <textarea rows={3} {...register('problemDescription')} />
          <small>{formState.errors.problemDescription?.message}</small>
        </label>
        <label className="wide-field">
          Megjegyzés
          <textarea rows={2} {...register('notes')} />
          <small>{formState.errors.notes?.message}</small>
        </label>
      </div>
      <div className="form-actions">
        <button type="button" className="button secondary" onClick={onCancel}>Mégse</button>
        <button type="submit" className="button" disabled={isSubmitting}>
          {isSubmitting ? 'Mentés…' : 'Időpont mentése'}
        </button>
      </div>
    </form>
  )
}
