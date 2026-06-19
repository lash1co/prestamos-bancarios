import { FormEvent, useState } from 'react'
import { Navigate, useNavigate } from 'react-router-dom'
import { getApiErrorMessage } from '../api/getApiErrorMessage'
import { ApiControllers, AuthenticationEndpoints } from '../constants/apiRoutes'
import { useApiRequest } from '../hooks/useApiRequest'
import { useAuth } from '../hooks/useAuth'
import { LoginRequest, Session } from '../models/authModels'

export function LoginPage() {
  const { session, login } = useAuth()
  const { post } = useApiRequest()
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)
  if (session) return <Navigate to="/" replace />

  async function submit(event: FormEvent) {
    event.preventDefault()
    if (!email.includes('@') || password.length < 8) return setError('Ingresa credenciales válidas.')
    setLoading(true); setError('')
    try {
      const authenticatedSession = await post<Session, LoginRequest>(
        ApiControllers.Authentication,
        AuthenticationEndpoints.Login,
        { email, password }
      )
      login(authenticatedSession); navigate('/')
    } catch (e) { setError(getApiErrorMessage(e)) }
    finally { setLoading(false) }
  }

  return <div className="login-page">
    <section className="login-copy">
      <div className="brand light"><span>PB</span><div>Préstamos<br/><small>Gestión bancaria</small></div></div>
      <div><p className="eyebrow">Decisiones financieras claras</p><h1>Tu crédito,<br/>bajo control.</h1>
      <p>Solicita, consulta y administra préstamos desde un espacio seguro y sencillo.</p></div>
      <small>Conexión protegida mediante autenticación JWT</small>
    </section>
    <section className="login-form">
      <form onSubmit={submit}>
        <p className="eyebrow">Bienvenido</p><h2>Inicia sesión</h2>
        <p className="muted">Accede con tu cuenta de cliente o administrador.</p>
        {error && <div className="alert">{error}</div>}
        <label>Correo electrónico<input type="email" value={email} onChange={e => setEmail(e.target.value)} placeholder="nombre@correo.com" required /></label>
        <label>Contraseña<input type="password" value={password} onChange={e => setPassword(e.target.value)} placeholder="Mínimo 8 caracteres" required /></label>
        <button className="primary" disabled={loading}>{loading ? 'Ingresando…' : 'Ingresar'}</button>
        <div className="demo"><strong>Usuarios de demostración</strong><span>Admin: admin@prestamos.com / Admin123!</span><span>Cliente: cliente@prestamos.com / Customer123!</span></div>
      </form>
    </section>
  </div>
}
