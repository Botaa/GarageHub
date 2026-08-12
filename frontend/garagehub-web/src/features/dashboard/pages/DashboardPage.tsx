import { useQuery } from '@tanstack/react-query'
import { useState } from 'react'
import { Link } from 'react-router-dom'
import { useAuth } from '../../auth/useAuth'
import { workOrderStatusLabels } from '../../workOrders/status'
import type { WorkOrderStatus } from '../../workOrders/types'
import { getDashboard, hangfireDashboardUrl, prepareHangfireDashboard } from '../api/dashboardApi'
import { Icon } from '../../../shared/components/Icon'

const appointmentStatusLabels = {
  Requested: 'Kérés',
  Confirmed: 'Megerősítve',
  Cancelled: 'Lemondva',
  Completed: 'Teljesítve',
}

const roleTitles = {
  Admin: 'Vezetői áttekintés',
  Manager: 'Vezetői áttekintés',
  Receptionist: 'Recepciós áttekintés',
  Mechanic: 'Saját műhelynézet',
}

function currency(value: number) {
  return new Intl.NumberFormat('hu-HU', { style: 'currency', currency: 'HUF', maximumFractionDigits: 0 }).format(value)
}

export function DashboardPage() {
  const { session } = useAuth()
  const role = session?.user.role ?? 'Mechanic'
  const [openingJobs, setOpeningJobs] = useState(false)
  const dashboardQuery = useQuery({
    queryKey: ['dashboard', role],
    queryFn: getDashboard,
    refetchInterval: 60_000,
  })

  if (dashboardQuery.isLoading) return <section className="page-stack"><header><p className="eyebrow">GarageHub</p><h1>Dashboard</h1></header><section className="card"><p>Statisztikák betöltése…</p></section></section>
  if (dashboardQuery.isError || !dashboardQuery.data) return <section className="page-stack"><header><p className="eyebrow">GarageHub</p><h1>Dashboard</h1></header><section className="card"><p className="error-message">A dashboard adatai nem tölthetők be.</p><button className="button" type="button" onClick={() => dashboardQuery.refetch()}>Újrapróbálás</button></section></section>

  const dashboard = dashboardQuery.data
  const statusCount = (status: WorkOrderStatus) => dashboard.workOrdersByStatus.find((item) => item.status === status)?.count ?? 0
  const isFinancial = role === 'Admin' || role === 'Manager'
  const isMechanic = role === 'Mechanic'
  const maxStatusCount = Math.max(1, ...dashboard.workOrdersByStatus.map((item) => item.count))
  const maxWorkload = Math.max(1, ...dashboard.mechanicWorkload.map((item) => item.activeWorkOrders))

  const openBackgroundJobs = async () => {
    const popup = window.open('about:blank', 'garagehub-hangfire')
    setOpeningJobs(true)
    try {
      await prepareHangfireDashboard()
      if (popup) popup.location.href = hangfireDashboardUrl
      else window.location.assign(hangfireDashboardUrl)
    } catch {
      popup?.close()
    } finally {
      setOpeningJobs(false)
    }
  }

  return <section className="page-stack dashboard-page">
    <header className="page-header">
      <div><p className="eyebrow">GarageHub · Élő adatok</p><h1>{roleTitles[role]}</h1><p className="muted">Üdv, {session?.user.firstName}! A nézet munkalapváltozáskor automatikusan frissül.</p></div>
      <div className="dashboard-header-actions"><small className="dashboard-updated">Frissítve: {new Date(dashboard.generatedAt).toLocaleTimeString('hu-HU', { hour: '2-digit', minute: '2-digit' })}</small>{role === 'Admin' && <button className="button secondary" type="button" disabled={openingJobs} onClick={openBackgroundJobs}>{openingJobs ? 'Megnyitás…' : 'Háttérfolyamatok'}</button>}</div>
    </header>

    <section className="dashboard-stats">
      {!isMechanic && <article className="card dashboard-stat"><span className="stat-icon blue"><Icon name="calendar" /></span><div><small>Mai időpontok</small><strong>{dashboard.summary.todayAppointments}</strong></div></article>}
      <article className="card dashboard-stat"><span className="stat-icon purple"><Icon name="wrench" /></span><div><small>{isMechanic ? 'Saját aktív munkalap' : 'Aktív munkalapok'}</small><strong>{dashboard.summary.activeWorkOrders}</strong></div></article>
      {isMechanic && <article className="card dashboard-stat"><span className="stat-icon blue"><Icon name="settings" /></span><div><small>Javítás alatt</small><strong>{statusCount('InRepair')}</strong></div></article>}
      {isMechanic && <article className="card dashboard-stat"><span className="stat-icon amber"><Icon name="clock" /></span><div><small>Alkatrészre vár</small><strong>{statusCount('WaitingForParts')}</strong></div></article>}
      <article className="card dashboard-stat"><span className="stat-icon green"><Icon name="check" /></span><div><small>Átvehető járművek</small><strong>{dashboard.summary.readyForPickup}</strong></div></article>
      {!isMechanic && <article className="card dashboard-stat"><span className="stat-icon red"><Icon name="warning" /></span><div><small>Alacsony készlet</small><strong>{dashboard.summary.lowStockItems}</strong></div></article>}
      {isFinancial && <article className="card dashboard-stat revenue"><span className="stat-icon green"><Icon name="money" /></span><div><small>Havi kifizetett bevétel</small><strong>{currency(dashboard.summary.monthlyRevenue ?? 0)}</strong></div></article>}
    </section>

    <section className="dashboard-grid">
      <article className="card dashboard-chart">
        <div className="detail-header"><div><p className="eyebrow">Munkafolyamat</p><h2>Munkalapok státusz szerint</h2></div><Link to="/work-orders">Összes munkalap</Link></div>
        {dashboard.workOrdersByStatus.length === 0 ? <p className="muted">Még nincs megjeleníthető munkalap.</p> : <div className="bar-chart">{dashboard.workOrdersByStatus.map((item) => <div className="bar-row" key={item.status}><span>{workOrderStatusLabels[item.status]}</span><div><i style={{ width: `${Math.max(6, item.count / maxStatusCount * 100)}%` }} /></div><strong>{item.count}</strong></div>)}</div>}
      </article>

      {isFinancial && <article className="card dashboard-chart">
        <div><p className="eyebrow">Csapat</p><h2>Aktív szerelői terhelés</h2></div>
        {dashboard.mechanicWorkload.length === 0 ? <p className="muted">Nincs szerelőhöz rendelt aktív munkalap.</p> : <div className="bar-chart workload-chart">{dashboard.mechanicWorkload.map((item) => <div className="bar-row" key={item.mechanicId}><span>{item.mechanicName}</span><div><i style={{ width: `${Math.max(8, item.activeWorkOrders / maxWorkload * 100)}%` }} /></div><strong>{item.activeWorkOrders}</strong></div>)}</div>}
      </article>}

      {!isFinancial && !isMechanic && <article className="card dashboard-focus">
        <p className="eyebrow">Recepció</p><h2>Mai fókusz</h2>
        <p><strong>{dashboard.summary.todayAppointments}</strong> időpont és <strong>{dashboard.summary.readyForPickup}</strong> átvehető jármű igényel figyelmet.</p>
        <div className="table-actions"><Link className="button" to="/appointments">Időpontok</Link><Link className="button secondary" to="/work-orders">Átadásra várók</Link></div>
      </article>}
    </section>

    <article className="card">
      <div className="detail-header"><div><p className="eyebrow">{isMechanic ? 'Saját feladatok' : 'Műhely'}</p><h2>{isMechanic ? 'Aktív munkalapjaim' : 'Legutóbb módosított aktív munkalapok'}</h2></div><Link to="/work-orders">Munkalapok megnyitása</Link></div>
      {dashboard.recentWorkOrders.length === 0 ? <p className="muted">Jelenleg nincs aktív munkalap.</p> : <div className="table-scroll"><table><thead><tr><th>Munkalap</th><th>Ügyfél</th><th>Jármű</th>{!isMechanic && <th>Szerelő</th>}<th>Státusz</th></tr></thead><tbody>{dashboard.recentWorkOrders.map((item) => <tr key={item.id}><td><strong>{item.workOrderNumber}</strong><br /><small>{item.reportedIssue}</small></td><td>{item.customerName}</td><td>{item.licensePlate}<br /><small>{item.vehicleName}</small></td>{!isMechanic && <td>{item.mechanicName ?? 'Nincs hozzárendelve'}</td>}<td><span className={`status-badge status-${item.status.toLowerCase()}`}>{workOrderStatusLabels[item.status]}</span></td></tr>)}</tbody></table></div>}
    </article>

    {!isMechanic && <article className="card">
      <div className="detail-header"><div><p className="eyebrow">Napi program</p><h2>Mai időpontok</h2></div><Link to="/appointments">Naptár megnyitása</Link></div>
      {dashboard.todaySchedule.length === 0 ? <p className="muted">Mára nincs aktív időpont.</p> : <div className="dashboard-schedule">{dashboard.todaySchedule.map((appointment) => <div key={appointment.id}><time>{new Date(appointment.scheduledStart).toLocaleTimeString('hu-HU', { hour: '2-digit', minute: '2-digit' })}</time><span><strong>{appointment.customerName}</strong><small>{appointment.licensePlate} · {appointment.vehicleName}</small><small>{appointment.problemDescription}</small></span><span className={`status-badge status-${appointment.status.toLowerCase()}`}>{appointmentStatusLabels[appointment.status]}</span></div>)}</div>}
    </article>}
  </section>
}
