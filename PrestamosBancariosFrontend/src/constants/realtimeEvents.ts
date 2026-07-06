export const RealtimeEvents = {
  LoanCreated: 'LoanCreated',
  LoanStatusChanged: 'LoanStatusChanged'
} as const

export const RealtimeHubs = {
  Loans: '/hubs/loans'
} as const
