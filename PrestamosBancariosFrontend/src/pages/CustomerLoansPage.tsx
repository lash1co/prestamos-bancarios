import { FormEvent, useCallback, useEffect, useState } from 'react'
import { getApiErrorMessage } from '../api/getApiErrorMessage'
import { StatusBadge } from '../components/StatusBadge'
import { ApiControllers, LoanEndpoints } from '../constants/apiRoutes'
import { useApiRequest } from '../hooks/useApiRequest'
import { useLoanNotifications } from '../hooks/useLoanNotifications'
import { CreateLoanRequest, Loan } from '../models/loanModels'

const money = new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP', maximumFractionDigits: 0 })

export function CustomerLoansPage() {
  const { get, post, remove } = useApiRequest()
  const [loans, setLoans] = useState<Loan[]>([])
  const [amount, setAmount] = useState('')
  const [months, setMonths] = useState('12')
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')
  const load = useCallback(async () => {
    try { setLoans(await get<Loan[]>(ApiControllers.Loans, LoanEndpoints.MyLoans)) }
    catch (e) { setError(getApiErrorMessage(e)) }
  }, [get])
  useEffect(() => { void load() }, [load])
  useLoanNotifications({ onLoanStatusChanged: load })

  async function submit(event: FormEvent) {
    event.preventDefault(); setError(''); setMessage('')
    const value = Number(amount)
    if (value < 100000 || value > 1000000000) return setError('El monto debe estar entre $100.000 y $1.000.000.000.')
    try {
      await post<Loan, CreateLoanRequest>(ApiControllers.Loans, LoanEndpoints.Root, {
        amount: value,
        termInMonths: Number(months)
      })
      setAmount(''); setMonths('12'); setMessage('Solicitud enviada correctamente.'); await load()
    } catch (e) { setError(getApiErrorMessage(e)) }
  }

  async function cancel(id: string) {
    if (!confirm('¿Deseas cancelar esta solicitud?')) return
    try {
      await remove(ApiControllers.Loans, LoanEndpoints.ById(id))
      await load()
    } catch (e) { setError(getApiErrorMessage(e)) }
  }

  return <div className="page">
    <header><div><p className="eyebrow">Área de cliente</p><h1>Mis préstamos</h1><p>Solicita un crédito y sigue cada decisión.</p></div></header>
    <div className="grid two">
      <section className="card">
        <h2>Nueva solicitud</h2><p className="muted">Completa los datos financieros de tu solicitud.</p>
        {error && <div className="alert">{error}</div>}{message && <div className="success">{message}</div>}
        <form onSubmit={submit}>
          <label>Monto solicitado (COP)<input type="number" min="100000" max="1000000000" step="1000" value={amount} onChange={e => setAmount(e.target.value)} required /></label>
          <label>Plazo<select value={months} onChange={e => setMonths(e.target.value)}>
            {[6, 12, 18, 24, 36, 48, 60, 120, 240, 360].map(x => <option key={x} value={x}>{x} meses</option>)}
          </select></label>
          <button className="primary">Enviar solicitud</button>
        </form>
      </section>
      <section className="card summary"><span>Solicitudes totales</span><strong>{loans.length}</strong>
        <div><span>Pendientes <b>{loans.filter(x => x.status === 'Pending').length}</b></span>
        <span>Aprobadas <b>{loans.filter(x => x.status === 'Approved').length}</b></span></div>
      </section>
    </div>
    <section className="card table-card"><div className="section-title"><h2>Historial</h2><button className="secondary" onClick={load}>Actualizar</button></div>
      <div className="table-wrap"><table><thead><tr><th>Fecha</th><th>Monto</th><th>Plazo</th><th>Estado</th><th>Detalle</th><th></th></tr></thead>
      <tbody>{loans.map(loan => <tr key={loan.id}><td>{new Date(loan.requestedAtUtc).toLocaleDateString('es-CO')}</td><td>{money.format(loan.amount)}</td>
        <td>{loan.termInMonths} meses</td><td><StatusBadge status={loan.status}/></td><td>{loan.rejectionReason ?? '—'}</td>
        <td>{loan.status === 'Pending' && <button className="danger-link" onClick={() => cancel(loan.id)}>Cancelar</button>}</td></tr>)}
        {!loans.length && <tr><td colSpan={6} className="empty">Aún no tienes solicitudes.</td></tr>}</tbody></table></div>
    </section>
  </div>
}
