export type Customer = {
  id: string
  firstName: string
  lastName: string
  email: string | null
  phoneNumber: string
  vehicleCount: number
}

export type CustomerInput = {
  firstName: string
  lastName: string
  email: string | null
  phoneNumber: string
  addressLine: string | null
  city: string | null
  postalCode: string | null
  notes: string | null
}

export type CustomerPage = {
  items: Customer[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}
