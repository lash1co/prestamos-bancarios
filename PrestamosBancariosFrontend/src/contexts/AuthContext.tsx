import { createContext, ReactNode, useMemo, useState } from 'react'
import { StorageKeys } from '../constants/storageKeys'
import { Session } from '../models/authModels'

export interface AuthContextValue {
  session: Session | null
  login: (session: Session) => void
  logout: () => void
}

export const AuthContext = createContext<AuthContextValue | null>(null)

function getStoredSession(): Session | null {
  const storedSession = sessionStorage.getItem(StorageKeys.Session)
  if (!storedSession) return null

  const session = JSON.parse(storedSession) as Session
  if (new Date(session.expiresAtUtc) <= new Date()) {
    sessionStorage.removeItem(StorageKeys.Session)
    return null
  }

  return session
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(getStoredSession)

  const value = useMemo<AuthContextValue>(() => ({
    session,
    login: nextSession => {
      sessionStorage.setItem(StorageKeys.Session, JSON.stringify(nextSession))
      setSession(nextSession)
    },
    logout: () => {
      sessionStorage.removeItem(StorageKeys.Session)
      setSession(null)
    }
  }), [session])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
