export type LoanStatus = 'Pending' | 'Approved' | 'Rejected' | 'Cancelled'

export interface Loan {
  id: string
  customerName: string
  amount: number
  termInMonths: number
  status: LoanStatus
  requestedAtUtc: string
  rejectionReason?: string
  rowVersion: string
}

export interface PagedLoans {
  items: Loan[]
  total: number
}

export interface CreateLoanRequest {
  amount: number
  termInMonths: number
}

export interface LoanDecisionRequest {
  decision: 'Approved' | 'Rejected'
  reason: string | null
  rowVersion: string
}
