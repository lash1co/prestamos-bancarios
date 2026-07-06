import { useCallback, useEffect, useState } from 'react'
import { getApiErrorMessage } from '../api/getApiErrorMessage'
import { StatusBadge } from '../components/StatusBadge'
import { AdminLoanEndpoints, ApiControllers } from '../constants/apiRoutes'
import { useApiRequest } from '../hooks/useApiRequest'
import { useLoanNotifications } from '../hooks/useLoanNotifications'
import { Loan, LoanDecisionRequest, LoanStatus, PagedLoans } from '../models/loanModels'

const money = new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP', maximumFractionDigits: 0 })

export function AdminLoansPage() {
  const { get, patch } = useApiRequest()
  const [data, setData] = useState<PagedLoans>({ items: [], total: 0 })
  const [status, setStatus] = useState<LoanStatus | ''>('')
  const [error, setError] = useState('')
  const load = useCallback(async () => {
    try {
      setData(await get<PagedLoans>(ApiControllers.AdminLoans, AdminLoanEndpoints.Root, {
        params: { status: status || undefined }
      }))
    } catch (e) { setError(getApiErrorMessage(e)) }
  }, [get, status])
  useEffect(() => { void load() }, [load])
  useLoanNotifications({
    onLoanCreated: load,
    onLoanStatusChanged: load
  })

  async function decide(loan: Loan, decision: 'Approved' | 'Rejected') {
    let reason: string | null = null
    if (decision === 'Rejected') {
      reason = prompt('Indica el motivo del rechazo:')
      if (!reason?.trim()) return
    } else if (!confirm('¿Confirmas la aprobación de esta solicitud?')) return
    try {
      await patch<Loan, LoanDecisionRequest>(
        ApiControllers.AdminLoans,
        AdminLoanEndpoints.Decision(loan.id),
        { decision, reason, rowVersion: loan.rowVersion }
      )
      await load()
    } catch (e) { setError(getApiErrorMessage(e)) }
  }

  return <div className="page">
    <header><div><p className="eyebrow">Administración</p><h1>Solicitudes de préstamo</h1><p>Revisa y decide solicitudes con trazabilidad.</p></div>
      <select value={status} onChange={e => setStatus(e.target.value as LoanStatus | '')}><option value="">Todos los estados</option>
      <option value="Pending">Pendientes</option><option value="Approved">Aprobados</option><option value="Rejected">Rechazados</option><option value="Cancelled">Cancelados</option></select></header>
    {error && <div className="alert">{error}</div>}
    <div className="stats"><div className="card"><span>Resultados</span><strong>{data.total}</strong></div>
      <div className="card"><span>Pendientes visibles</span><strong>{data.items.filter(x => x.status === 'Pending').length}</strong></div></div>
    <section className="card table-card"><div className="section-title"><h2>Solicitudes</h2><button className="secondary" onClick={load}>Actualizar</button></div>
      <div className="table-wrap"><table><thead><tr><th>Cliente</th><th>Monto</th><th>Plazo</th><th>Fecha</th><th>Estado</th><th>Acciones</th></tr></thead>
      <tbody>{data.items.map(loan => <tr key={loan.id}><td><strong>{loan.customerName}</strong></td><td>{money.format(loan.amount)}</td><td>{loan.termInMonths} meses</td>
        <td>{new Date(loan.requestedAtUtc).toLocaleDateString('es-CO')}</td><td><StatusBadge status={loan.status}/></td>
        <td className="actions">{loan.status === 'Pending' ? <><button className="approve" onClick={() => decide(loan, 'Approved')}>Aprobar</button>
          <button className="reject" onClick={() => decide(loan, 'Rejected')}>Rechazar</button></> : <span className="muted">{loan.rejectionReason ?? 'Procesado'}</span>}</td></tr>)}
        {!data.items.length && <tr><td colSpan={6} className="empty">No hay solicitudes con este filtro.</td></tr>}</tbody></table></div>
    </section>
  </div>
}
