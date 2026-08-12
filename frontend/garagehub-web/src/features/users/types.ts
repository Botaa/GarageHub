import type { AppRole } from '../../shared/auth/session'

export type User = {
  id: string
  email: string
  firstName: string
  lastName: string
  role: AppRole
  isActive: boolean
  createdAt: string
}

export type UserInput = {
  email: string
  password: string
  firstName: string
  lastName: string
  role: AppRole
}
