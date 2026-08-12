import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { userSchema, type UserFormValues } from '../schemas/userSchema'
import type { UserInput } from '../types'

type UserFormProps = {
  isSubmitting: boolean
  onCancel: () => void
  onSubmit: (user: UserInput) => void
}

export function UserForm({ isSubmitting, onCancel, onSubmit }: UserFormProps) {
  const { register, handleSubmit, formState } = useForm<UserFormValues>({
    resolver: zodResolver(userSchema),
    defaultValues: {
      firstName: '',
      lastName: '',
      email: '',
      password: '',
      role: 'Receptionist',
    },
  })

  return (
    <form className="user-form" onSubmit={handleSubmit(onSubmit)}>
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
          <input type="email" autoComplete="off" {...register('email')} />
          <small>{formState.errors.email?.message}</small>
        </label>
        <label>
          Szerepkör
          <select {...register('role')}>
            <option value="Admin">Admin</option>
            <option value="Manager">Manager</option>
            <option value="Receptionist">Receptionist</option>
            <option value="Mechanic">Mechanic</option>
          </select>
        </label>
        <label className="wide-field">
          Kezdő jelszó
          <input type="password" autoComplete="new-password" {...register('password')} />
          <small>{formState.errors.password?.message}</small>
        </label>
      </div>
      <div className="form-actions">
        <button type="button" className="button secondary" onClick={onCancel}>Mégse</button>
        <button type="submit" className="button" disabled={isSubmitting}>
          {isSubmitting ? 'Mentés…' : 'Felhasználó létrehozása'}
        </button>
      </div>
    </form>
  )
}
