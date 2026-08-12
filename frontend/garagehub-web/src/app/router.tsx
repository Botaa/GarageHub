import { Suspense, type ComponentType, type LazyExoticComponent } from 'react'
import { createBrowserRouter } from 'react-router-dom'
import { AppLayout } from '../shared/layouts/AppLayout'
import { ProtectedRoute } from '../features/auth/components/ProtectedRoute'
import { RoleProtectedRoute } from '../features/auth/components/RoleProtectedRoute'
import { AppointmentsPage, CustomersPage, DashboardPage, InventoryPage, InvoicesPage, LoginPage, UnauthorizedPage, UsersPage, VehiclesPage, WorkOrdersPage } from './lazyPages'

function routeElement(Page: LazyExoticComponent<ComponentType>) {
  return <Suspense fallback={<section className="card route-loader" aria-live="polite"><span className="loading-spinner" /> <span>Oldal betöltése…</span></section>}><Page /></Suspense>
}

export const router = createBrowserRouter([
  { path: '/login', element: routeElement(LoginPage) },
  {
    element: <ProtectedRoute />,
    children: [
      {
        path: '/',
        element: <AppLayout />,
        children: [
          { index: true, element: routeElement(DashboardPage) },
          { path: 'vehicles', element: routeElement(VehiclesPage) },
          { path: 'work-orders', element: routeElement(WorkOrdersPage) },
          { path: 'inventory', element: routeElement(InventoryPage) },
          { path: 'unauthorized', element: routeElement(UnauthorizedPage) },
          {
            element: <RoleProtectedRoute allowedRoles={['Admin', 'Manager', 'Receptionist']} />,
            children: [
              { path: 'customers', element: routeElement(CustomersPage) },
              { path: 'appointments', element: routeElement(AppointmentsPage) },
              { path: 'invoices', element: routeElement(InvoicesPage) },
            ],
          },
          {
            element: <RoleProtectedRoute allowedRoles={['Admin']} />,
            children: [{ path: 'users', element: routeElement(UsersPage) }],
          },
        ],
      },
    ],
  },
])
