import { useContext } from 'react'
import { RealtimeContext } from './realtimeContext'

export function useRealtime() {
  const value = useContext(RealtimeContext)
  if (!value) throw new Error('useRealtime must be used within RealtimeProvider.')
  return value
}
