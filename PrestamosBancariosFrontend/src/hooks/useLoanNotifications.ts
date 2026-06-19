import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'
import { useEffect, useRef } from 'react'
import { RealtimeEvents, RealtimeHubs } from '../constants/realtimeEvents'
import { useAuth } from './useAuth'

interface LoanNotificationHandlers {
  onLoanCreated?: (loanId: string) => void | Promise<void>
  onLoanStatusChanged?: (loanId: string) => void | Promise<void>
}

export function useLoanNotifications({
  onLoanCreated,
  onLoanStatusChanged
}: LoanNotificationHandlers) {
  const { session } = useAuth()
  const handlersRef = useRef({ onLoanCreated, onLoanStatusChanged })

  useEffect(() => {
    handlersRef.current = { onLoanCreated, onLoanStatusChanged }
  }, [onLoanCreated, onLoanStatusChanged])

  useEffect(() => {
    if (!session) return

    const connection = new HubConnectionBuilder()
      .withUrl(RealtimeHubs.Loans, {
        accessTokenFactory: () => session.accessToken
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build()

    connection.on(RealtimeEvents.LoanCreated, (loanId: string) =>
      handlersRef.current.onLoanCreated?.(loanId))
    connection.on(RealtimeEvents.LoanStatusChanged, (loanId: string) =>
      handlersRef.current.onLoanStatusChanged?.(loanId))

    void connection.start().catch(error => {
      console.error('No fue posible conectar las notificaciones en tiempo real.', error)
    })

    return () => {
      connection.off(RealtimeEvents.LoanCreated)
      connection.off(RealtimeEvents.LoanStatusChanged)
      void connection.stop()
    }
  }, [session])
}
