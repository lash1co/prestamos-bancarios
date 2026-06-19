import { LoanStatus } from '../models/loanModels'

const labels: Record<LoanStatus, string> = {
  Pending: 'Pendiente', Approved: 'Aprobado', Rejected: 'Rechazado', Cancelled: 'Cancelado'
}

export function StatusBadge({ status }: { status: LoanStatus }) {
  return <span className={`badge ${status.toLowerCase()}`}>{labels[status]}</span>
}
