export const ApiControllers = {
  Authentication: 'auth',
  Users: 'users',
  Loans: 'loans',
  AdminLoans: 'admin/loans'
} as const

export const AuthenticationEndpoints = {
  Login: 'login'
} as const

export const UserEndpoints = {
  Root: '',
  Status: (userId: string) => `${userId}/status`
} as const

export const LoanEndpoints = {
  Root: '',
  MyLoans: 'my',
  ById: (loanId: string) => loanId
} as const

export const AdminLoanEndpoints = {
  Root: '',
  Decision: (loanId: string) => `${loanId}/decision`
} as const

export function buildApiPath(controller: string, endpoint = '') {
  const normalizedController = controller.replace(/^\/+|\/+$/g, '')
  const normalizedEndpoint = endpoint.replace(/^\/+|\/+$/g, '')
  return normalizedEndpoint ? `${normalizedController}/${normalizedEndpoint}` : normalizedController
}
