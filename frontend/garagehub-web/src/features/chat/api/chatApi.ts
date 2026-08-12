import { apiClient } from '../../../shared/api/client'
import type { ChatMessage } from '../types'

export async function getChatMessages(take = 50) {
  const response = await apiClient.get<ChatMessage[]>('/chat/messages', { params: { take } })
  return response.data
}

export async function postChatMessage(content: string) {
  const response = await apiClient.post<ChatMessage>('/chat/messages', { content })
  return response.data
}
