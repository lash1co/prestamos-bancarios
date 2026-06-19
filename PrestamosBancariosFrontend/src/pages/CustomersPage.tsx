import { FormEvent, useCallback, useEffect, useState } from 'react'
import { getApiErrorMessage } from '../api/getApiErrorMessage'
import { ApiControllers, UserEndpoints } from '../constants/apiRoutes'
import { useApiRequest } from '../hooks/useApiRequest'
import { CreateCustomerRequest, User } from '../models/userModels'

export function CustomersPage() {
  const { get, post, patch } = useApiRequest()
  const [users, setUsers] = useState<User[]>([])
  const [form, setForm] = useState({ firstName: '', lastName: '', email: '', password: '' })
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const load = useCallback(async () => {
    try { setUsers(await get<User[]>(ApiControllers.Users, UserEndpoints.Root)) }
    catch (e) { setError(getApiErrorMessage(e)) }
  }, [get])
  useEffect(() => { void load() }, [load])

  async function submit(event: FormEvent) {
    event.preventDefault(); setError(''); setMessage('')
    if (form.password.length < 8 || !/[A-Z]/.test(form.password) || !/\d/.test(form.password))
      return setError('La contraseña requiere 8 caracteres, una mayúscula y un número.')
    try {
      await post<User, CreateCustomerRequest>(ApiControllers.Users, UserEndpoints.Root, form)
      setForm({ firstName: '', lastName: '', email: '', password: '' }); setMessage('Cliente creado correctamente.'); await load()
    } catch (e) { setError(getApiErrorMessage(e)) }
  }

  async function toggle(user: User) {
    try {
      await patch<void, { isActive: boolean }>(
        ApiControllers.Users,
        UserEndpoints.Status(user.id),
        { isActive: !user.isActive }
      )
      await load()
    } catch (e) { setError(getApiErrorMessage(e)) }
  }

  const customers = users.filter(x => x.role === 'Customer')
  return <div className="page">
    <header><div><p className="eyebrow">Administración</p><h1>Clientes</h1><p>Crea cuentas y controla su acceso al sistema.</p></div></header>
    <div className="grid customer-grid">
      <section className="card"><h2>Nuevo cliente</h2><p className="muted">El cliente podrá solicitar préstamos al iniciar sesión.</p>
        {error && <div className="alert">{error}</div>}{message && <div className="success">{message}</div>}
        <form onSubmit={submit}><div className="form-row">
          <label>Nombre<input value={form.firstName} onChange={e => setForm({ ...form, firstName: e.target.value })} required /></label>
          <label>Apellido<input value={form.lastName} onChange={e => setForm({ ...form, lastName: e.target.value })} required /></label></div>
          <label>Correo<input type="email" value={form.email} onChange={e => setForm({ ...form, email: e.target.value })} required /></label>
          <label>Contraseña<input type="password" value={form.password} onChange={e => setForm({ ...form, password: e.target.value })} required /></label>
          <button className="primary">Crear cliente</button></form>
      </section>
      <section className="card table-card"><div className="section-title"><h2>Clientes registrados</h2><span>{customers.length}</span></div>
        <div className="table-wrap"><table><thead><tr><th>Cliente</th><th>Correo</th><th>Estado</th><th></th></tr></thead>
        <tbody>{customers.map(user => <tr key={user.id}><td>{user.firstName} {user.lastName}</td><td>{user.email}</td>
          <td><span className={`badge ${user.isActive ? 'approved' : 'cancelled'}`}>{user.isActive ? 'Activo' : 'Inactivo'}</span></td>
          <td><button className="secondary" onClick={() => toggle(user)}>{user.isActive ? 'Desactivar' : 'Activar'}</button></td></tr>)}</tbody></table></div>
      </section>
    </div>
  </div>
}
