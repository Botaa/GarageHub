import { QueryClientProvider } from '@tanstack/react-query'
import { RouterProvider } from 'react-router-dom'
import { queryClient } from './queryClient'
import { router } from './router'
import { PwaUpdatePrompt } from '../shared/components/PwaUpdatePrompt'
import { AuthProvider } from '../features/auth/AuthProvider'
import { RealtimeProvider } from '../features/chat/RealtimeProvider'

export function AppProviders() {
  return (
    <QueryClientProvider client={queryClient}>
      <AuthProvider>
        <RealtimeProvider>
          <RouterProvider router={router} />
        </RealtimeProvider>
      </AuthProvider>
      <PwaUpdatePrompt />
    </QueryClientProvider>
  )
}
