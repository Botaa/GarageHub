export type ChatMessage = {
  id: string
  senderUserId: string
  senderName: string
  senderRole: string
  content: string
  createdAt: string
}

export type RealtimeNotification = {
  workOrderId: string
  title: string
  message: string
  createdAt: string
}

export type RealtimeStatus = 'connecting' | 'connected' | 'reconnecting' | 'disconnected'
