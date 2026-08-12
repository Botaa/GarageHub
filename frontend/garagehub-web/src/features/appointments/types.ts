export type AppointmentStatus = 'Requested' | 'Confirmed' | 'Cancelled' | 'Completed'

export type Appointment = {
  id: string
  customerId: string
  customerName: string
  vehicleId: string
  vehicleName: string
  licensePlate: string
  scheduledStart: string
  estimatedDurationMinutes: number
  problemDescription: string
  status: AppointmentStatus
  notes: string | null
  createdByName: string
  createdAt: string
  updatedAt: string | null
}

export type AppointmentInput = {
  customerId: string
  vehicleId: string
  scheduledStart: string
  estimatedDurationMinutes: number
  problemDescription: string
  notes: string | null
}

export type AppointmentPage = {
  items: Appointment[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}
