import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { customerSchema, type CustomerFormValues } from '../schemas/customerSchema'
import type { CustomerInput } from '../types'

type CustomerFormProps = {
  isSubmitting: boolean
  onCancel: () => void
  onSubmit: (customer: CustomerInput) => void
}

const emptyToNull = (value: string) => value.trim() || null

export function CustomerForm({ isSubmitting, onCancel, onSubmit }: CustomerFormProps) {
  const { register, handleSubmit, formState } = useForm<CustomerFormValues>({
    resolver: zodResolver(customerSchema),
    defaultValues: {
      firstName: '',
      lastName: '',
      email: '',
      phoneNumber: '',
      addressLine: '',
      city: '',
      postalCode: '',
      notes: '',
    },
  })

  const submit = (values: CustomerFormValues) => onSubmit({
    firstName: values.firstName.trim(),
    lastName: values.lastName.trim(),
    email: emptyToNull(values.email),
    phoneNumber: values.phoneNumber.trim(),
    addressLine: emptyToNull(values.addressLine),
    city: emptyToNull(values.city),
    postalCode: emptyToNull(values.postalCode),
    notes: emptyToNull(values.notes),
  })

  return (
    <form className="customer-form" onSubmit={handleSubmit(submit)}>
      <div className="form-grid">
        <label>
          Vezetéknév
          <input autoFocus {...register('lastName')} />
          <small>{formState.errors.lastName?.message}</small>
        </label>
        <label>
          Keresztnév
          <input {...register('firstName')} />
          <small>{formState.errors.firstName?.message}</small>
        </label>
        <label>
          E-mail
          <input type="email" {...register('email')} />
          <small>{formState.errors.email?.message}</small>
        </label>
        <label>
          Telefonszám
          <input {...register('phoneNumber')} />
          <small>{formState.errors.phoneNumber?.message}</small>
        </label>
        <label>
          Irányítószám
          <input {...register('postalCode')} />
        </label>
        <label>
          Város
          <input {...register('city')} />
        </label>
        <label className="wide-field">
          Cím
          <input {...register('addressLine')} />
        </label>
        <label className="wide-field">
          Megjegyzés
          <textarea rows={3} {...register('notes')} />
        </label>
      </div>
      <div className="form-actions">
        <button type="button" className="button secondary" onClick={onCancel}>
          Mégse
        </button>
        <button type="submit" className="button" disabled={isSubmitting}>
          {isSubmitting ? 'Mentés…' : 'Ügyfél mentése'}
        </button>
      </div>
    </form>
  )
}
