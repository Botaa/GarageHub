import type { AppointmentStatus } from '../appointments/types'
import type { WorkOrderStatus } from '../workOrders/types'

export type DashboardSummary = {
  todayAppointments: number
  activeWorkOrders: number
  readyForPickup: number
  lowStockItems: number
  monthlyRevenue: number | null
}

export type DashboardWorkOrder = {
  id: string
  workOrderNumber: string
  customerName: string
  licensePlate: string
  vehicleName: string
  reportedIssue: string
  status: WorkOrderStatus
  mechanicName: string | null
  createdAt: string
}

export type DashboardAppointment = {
  id: string
  customerName: string
  licensePlate: string
  vehicleName: string
  scheduledStart: string
  estimatedDurationMinutes: number
  problemDescription: string
  status: AppointmentStatus
}

export type Dashboard = {
  summary: DashboardSummary
  workOrdersByStatus: Array<{ status: WorkOrderStatus; count: number }>
  recentWorkOrders: DashboardWorkOrder[]
  todaySchedule: DashboardAppointment[]
  mechanicWorkload: Array<{ mechanicId: string; mechanicName: string; activeWorkOrders: number }>
  generatedAt: string
}
