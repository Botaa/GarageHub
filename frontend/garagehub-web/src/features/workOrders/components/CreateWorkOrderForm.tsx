import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import type { Appointment } from '../../appointments/types'
import { createWorkOrderSchema, type CreateWorkOrderFormValues } from '../schemas/workOrderSchema'
import type { CreateWorkOrderInput, MechanicOption } from '../types'

type Props = {
  appointments: Appointment[]
  mechanics: MechanicOption[]
  isSubmitting: boolean
  onCancel: () => void
  onSubmit: (input: CreateWorkOrderInput) => void
}

export function CreateWorkOrderForm({ appointments, mechanics, isSubmitting, onCancel, onSubmit }: Props) {
  const { register, handleSubmit, formState } = useForm<CreateWorkOrderFormValues>({
    resolver: zodResolver(createWorkOrderSchema),
    defaultValues: { appointmentId: '', assignedMechanicId: '', mileageAtService: '' },
  })

  return (
    <form className="work-order-form" onSubmit={handleSubmit((values) => onSubmit({
      appointmentId: values.appointmentId,
      assignedMechanicId: values.assignedMechanicId || null,
      mileageAtService: values.mileageAtService === '' ? null : Number(values.mileageAtService),
    }))}>
      <div className="form-grid">
        <label className="wide-field">Megerősített időpont
          <select autoFocus {...register('appointmentId')}>
            <option value="">Válassz időpontot</option>
            {appointments.map((appointment) => (
              <option key={appointment.id} value={appointment.id}>
                {new Date(appointment.scheduledStart).toLocaleString('hu-HU')} — {appointment.licensePlate} — {appointment.customerName}
              </option>
            ))}
          </select>
          <small>{formState.errors.appointmentId?.message}</small>
        </label>
        <label>Szerelő
          <select {...register('assignedMechanicId')}>
            <option value="">Még nincs hozzárendelve</option>
            {mechanics.map((mechanic) => <option key={mechanic.id} value={mechanic.id}>{mechanic.name}</option>)}
          </select>
        </label>
        <label>Kilométeróra állása
          <input inputMode="numeric" {...register('mileageAtService')} />
          <small>{formState.errors.mileageAtService?.message}</small>
        </label>
      </div>
      <div className="form-actions">
        <button type="button" className="button secondary" onClick={onCancel}>Mégse</button>
        <button type="submit" className="button" disabled={isSubmitting}>{isSubmitting ? 'Nyitás…' : 'Munkalap megnyitása'}</button>
      </div>
    </form>
  )
}
