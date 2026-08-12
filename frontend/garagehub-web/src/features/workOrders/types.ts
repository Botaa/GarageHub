export type WorkOrderStatus = 'Open' | 'WaitingForParts' | 'InRepair' | 'ReadyForPickup' | 'Closed' | 'Cancelled'

export type WorkOrderHistory = {
  fromStatus: WorkOrderStatus | null
  toStatus: WorkOrderStatus
  changedByName: string
  createdAt: string
}

export type WorkOrderItem = { id: string; inventoryItemId: string; description: string; quantity: number; unitPrice: number; totalPrice: number; createdAt: string }

export type WorkOrder = {
  id: string
  workOrderNumber: string
  customerId: string
  customerName: string
  vehicleId: string
  vehicleName: string
  licensePlate: string
  appointmentId: string
  assignedMechanicId: string | null
  assignedMechanicName: string | null
  reportedIssue: string
  diagnosis: string | null
  workPerformed: string | null
  status: WorkOrderStatus
  mileageAtService: number | null
  laborHours: number
  laborRate: number
  laborTotal: number
  partsTotal: number
  totalAmount: number
  createdAt: string
  closedAt: string | null
  updatedAt: string | null
  statusHistory: WorkOrderHistory[]
  items: WorkOrderItem[]
}

export type WorkOrderPage = {
  items: WorkOrder[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export type MechanicOption = { id: string; name: string }

export type CreateWorkOrderInput = {
  appointmentId: string
  assignedMechanicId: string | null
  mileageAtService: number | null
}

export type UpdateWorkOrderInput = {
  assignedMechanicId: string | null
  reportedIssue: string
  diagnosis: string | null
  workPerformed: string | null
  mileageAtService: number | null
  laborHours: number
  laborRate: number
  partsTotal: number
}
