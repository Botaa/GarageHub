import type { WorkOrderStatus } from './types'

export const workOrderStatusLabels: Record<WorkOrderStatus, string> = {
  Open: 'Nyitott',
  WaitingForParts: 'Alkatrészre vár',
  InRepair: 'Javítás alatt',
  ReadyForPickup: 'Átvehető',
  Closed: 'Lezárt',
  Cancelled: 'Törölt',
}
