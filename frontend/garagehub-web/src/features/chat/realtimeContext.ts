import { createContext } from 'react'
import type { ChatMessage, RealtimeNotification, RealtimeStatus } from './types'

export type RealtimeContextValue = {
  messages: ChatMessage[]
  status: RealtimeStatus
  latestNotification: RealtimeNotification | null
  sendMessage: (content: string) => Promise<void>
  dismissNotification: () => void
}

export const RealtimeContext = createContext<RealtimeContextValue | null>(null)
