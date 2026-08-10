import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import type { Customer } from '../../customers/types'
import { vehicleSchema, type VehicleFormValues } from '../schemas/vehicleSchema'
import type { VehicleInput } from '../types'

type VehicleFormProps = {
  customers: Customer[]
  isSubmitting: boolean
  onCancel: () => void
  onSubmit: (vehicle: VehicleInput) => void
}

const emptyToNull = (value: string) => value.trim() || null

export function VehicleForm({ customers, isSubmitting, onCancel, onSubmit }: VehicleFormProps) {
  const { register, handleSubmit, formState } = useForm<VehicleFormValues>({
    resolver: zodResolver(vehicleSchema),
    defaultValues: {
      customerId: '',
      licensePlate: '',
      vin: '',
      make: '',
      model: '',
      year: '',
      mileage: '',
      fuelType: '',
      engineCode: '',
      notes: '',
    },
  })

  const submit = (values: VehicleFormValues) => onSubmit({
    customerId: values.customerId,
    licensePlate: values.licensePlate.trim().toUpperCase(),
    vin: emptyToNull(values.vin)?.toUpperCase() ?? null,
    make: values.make.trim(),
    model: values.model.trim(),
    year: values.year === '' ? null : Number(values.year),
    mileage: Number(values.mileage),
    fuelType: emptyToNull(values.fuelType),
    engineCode: emptyToNull(values.engineCode)?.toUpperCase() ?? null,
    notes: emptyToNull(values.notes),
  })

  return (
    <form className="vehicle-form" onSubmit={handleSubmit(submit)}>
      <div className="form-grid">
        <label className="wide-field">
          Tulajdonos
          <select autoFocus {...register('customerId')}>
            <option value="">Válassz ügyfelet</option>
            {customers.map((customer) => (
              <option key={customer.id} value={customer.id}>
                {customer.lastName} {customer.firstName} — {customer.phoneNumber}
              </option>
            ))}
          </select>
          <small>{formState.errors.customerId?.message}</small>
        </label>
        <label>
          Rendszám
          <input placeholder="ABC-123" {...register('licensePlate')} />
          <small>{formState.errors.licensePlate?.message}</small>
        </label>
        <label>
          Alvázszám (VIN)
          <input {...register('vin')} />
          <small>{formState.errors.vin?.message}</small>
        </label>
        <label>
          Márka
          <input placeholder="Volkswagen" {...register('make')} />
          <small>{formState.errors.make?.message}</small>
        </label>
        <label>
          Modell
          <input placeholder="Golf" {...register('model')} />
          <small>{formState.errors.model?.message}</small>
        </label>
        <label>
          Évjárat
          <input inputMode="numeric" placeholder="2016" {...register('year')} />
          <small>{formState.errors.year?.message}</small>
        </label>
        <label>
          Kilométeróra (km)
          <input inputMode="numeric" placeholder="185000" {...register('mileage')} />
          <small>{formState.errors.mileage?.message}</small>
        </label>
        <label>
          Üzemanyag
          <select {...register('fuelType')}>
            <option value="">Nincs megadva</option>
            <option value="Benzin">Benzin</option>
            <option value="Dízel">Dízel</option>
            <option value="Hibrid">Hibrid</option>
            <option value="Elektromos">Elektromos</option>
            <option value="LPG">LPG</option>
            <option value="Egyéb">Egyéb</option>
          </select>
        </label>
        <label>
          Motorkód
          <input {...register('engineCode')} />
          <small>{formState.errors.engineCode?.message}</small>
        </label>
        <label className="wide-field">
          Megjegyzés
          <textarea rows={3} {...register('notes')} />
          <small>{formState.errors.notes?.message}</small>
        </label>
      </div>
      <div className="form-actions">
        <button type="button" className="button secondary" onClick={onCancel}>Mégse</button>
        <button type="submit" className="button" disabled={isSubmitting}>
          {isSubmitting ? 'Mentés…' : 'Jármű mentése'}
        </button>
      </div>
    </form>
  )
}
