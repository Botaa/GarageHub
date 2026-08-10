import { createBrowserRouter } from 'react-router-dom'
import { DashboardPage } from '../features/dashboard/pages/DashboardPage'
import { LoginPage } from '../features/auth/pages/LoginPage'
import { CustomersPage } from '../features/customers/pages/CustomersPage'
import { VehiclesPage } from '../features/vehicles/pages/VehiclesPage'
import { PlaceholderPage } from '../shared/components/PlaceholderPage'
import { AppLayout } from '../shared/layouts/AppLayout'

export const router = createBrowserRouter([
  { path: '/login', element: <LoginPage /> },
  {
    path: '/',
    element: <AppLayout />,
    children: [
      { index: true, element: <DashboardPage /> },
      { path: 'customers', element: <CustomersPage /> },
      { path: 'vehicles', element: <VehiclesPage /> },
      { path: 'appointments', element: <PlaceholderPage title="Időpontok" /> },
      { path: 'work-orders', element: <PlaceholderPage title="Munkalapok" /> },
      { path: 'inventory', element: <PlaceholderPage title="Készlet" /> },
      { path: 'invoices', element: <PlaceholderPage title="Számlák" /> },
    ],
  },
])
