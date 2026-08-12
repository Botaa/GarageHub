import { HubConnectionBuilder, HubConnectionState, LogLevel, type HubConnection } from '@microsoft/signalr'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import { useCallback, useEffect, useMemo, useRef, useState, type ReactNode } from 'react'
import { getStoredSession } from '../../shared/auth/session'
import { useAuth } from '../auth/useAuth'
import { getChatMessages, postChatMessage } from './api/chatApi'
import { RealtimeContext } from './realtimeContext'
import type { ChatMessage, RealtimeNotification, RealtimeStatus } from './types'

const apiBaseUrl = import.meta.env.VITE_API_URL ?? 'http://localhost:8080/api'
const hubUrl = `${apiBaseUrl.replace(/\/api\/?$/, '')}/hubs/staff`

function mergeMessages(current: ChatMessage[], incoming: ChatMessage[]) {
  const messages = new Map(current.map((message) => [message.id, message]))
  incoming.forEach((message) => messages.set(message.id, message))
  return [...messages.values()]
    .sort((left, right) => new Date(left.createdAt).getTime() - new Date(right.createdAt).getTime())
    .slice(-100)
}

export function RealtimeProvider({ children }: { children: ReactNode }) {
  const { session } = useAuth()
  const queryClient = useQueryClient()
  const connectionRef = useRef<HubConnection | null>(null)
  const [messages, setMessages] = useState<ChatMessage[]>([])
  const [status, setStatus] = useState<RealtimeStatus>('disconnected')
  const [latestNotification, setLatestNotification] = useState<RealtimeNotification | null>(null)
  const historyQuery = useQuery({
    queryKey: ['chat-messages'],
    queryFn: () => getChatMessages(50),
    enabled: Boolean(session),
    staleTime: 10_000,
  })

  useEffect(() => {
    if (historyQuery.data) setMessages((current) => mergeMessages(current, historyQuery.data))
  }, [historyQuery.data])

  useEffect(() => {
    if (!session) {
      setMessages([])
      setStatus('disconnected')
      return
    }

    let disposed = false
    const connection = new HubConnectionBuilder()
      .withUrl(hubUrl, { accessTokenFactory: () => getStoredSession()?.accessToken ?? '' })
      .withAutomaticReconnect([0, 2_000, 5_000, 10_000, 30_000])
      .configureLogging(LogLevel.Warning)
      .build()
    connectionRef.current = connection

    connection.on('ChatMessageReceived', (message: ChatMessage) => {
      setMessages((current) => mergeMessages(current, [message]))
    })
    connection.on('WorkOrderChanged', () => {
      void queryClient.invalidateQueries({ queryKey: ['work-orders'] })
      void queryClient.invalidateQueries({ queryKey: ['dashboard'] })
    })
    connection.on('NotificationReceived', (notification: RealtimeNotification) => {
      setLatestNotification(notification)
      void queryClient.invalidateQueries({ queryKey: ['work-orders'] })
      void queryClient.invalidateQueries({ queryKey: ['dashboard'] })
    })
    connection.onreconnecting(() => setStatus('reconnecting'))
    connection.onreconnected(() => setStatus('connected'))
    connection.onclose(() => setStatus('disconnected'))

    const start = async () => {
      setStatus('connecting')
      try {
        await connection.start()
        if (!disposed) setStatus('connected')
      } catch {
        if (!disposed) setStatus('disconnected')
      }
    }
    void start()

    return () => {
      disposed = true
      connectionRef.current = null
      void connection.stop()
    }
  }, [queryClient, session])

  const sendMessage = useCallback(async (content: string) => {
    const normalized = content.trim()
    if (!normalized) return
    const connection = connectionRef.current
    const message = connection?.state === HubConnectionState.Connected
      ? await connection.invoke<ChatMessage>('SendMessage', { content: normalized })
      : await postChatMessage(normalized)
    setMessages((current) => mergeMessages(current, [message]))
  }, [])

  const value = useMemo(() => ({
    messages,
    status,
    latestNotification,
    sendMessage,
    dismissNotification: () => setLatestNotification(null),
  }), [latestNotification, messages, sendMessage, status])

  return <RealtimeContext.Provider value={value}>
    {children}
    {latestNotification && <aside className="realtime-toast" role="status">
      <div><strong>{latestNotification.title}</strong><p>{latestNotification.message}</p></div>
      <button type="button" aria-label="Értesítés bezárása" onClick={() => setLatestNotification(null)}>×</button>
    </aside>}
  </RealtimeContext.Provider>
}
