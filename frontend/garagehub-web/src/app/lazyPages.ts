import { lazy } from 'react'

export const DashboardPage = lazy(() => import('../features/dashboard/pages/DashboardPage').then((module) => ({ default: module.DashboardPage })))
export const LoginPage = lazy(() => import('../features/auth/pages/LoginPage').then((module) => ({ default: module.LoginPage })))
export const CustomersPage = lazy(() => import('../features/customers/pages/CustomersPage').then((module) => ({ default: module.CustomersPage })))
export const VehiclesPage = lazy(() => import('../features/vehicles/pages/VehiclesPage').then((module) => ({ default: module.VehiclesPage })))
export const UnauthorizedPage = lazy(() => import('../features/auth/pages/UnauthorizedPage').then((module) => ({ default: module.UnauthorizedPage })))
export const UsersPage = lazy(() => import('../features/users/pages/UsersPage').then((module) => ({ default: module.UsersPage })))
export const AppointmentsPage = lazy(() => import('../features/appointments/pages/AppointmentsPage').then((module) => ({ default: module.AppointmentsPage })))
export const WorkOrdersPage = lazy(() => import('../features/workOrders/pages/WorkOrdersPage').then((module) => ({ default: module.WorkOrdersPage })))
export const InventoryPage = lazy(() => import('../features/inventory/pages/InventoryPage').then((module) => ({ default: module.InventoryPage })))
export const InvoicesPage = lazy(() => import('../features/invoices/pages/InvoicesPage').then((module) => ({ default: module.InvoicesPage })))
