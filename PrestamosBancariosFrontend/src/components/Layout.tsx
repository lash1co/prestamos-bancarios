import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'

export function Layout() {
  const { session, logout } = useAuth()
  const navigate = useNavigate()
  return <div className="app-shell">
    <aside>
      <div className="brand"><span>PB</span><div>Préstamos<br/><small>Gestión bancaria</small></div></div>
      <nav>
        {session?.user.role === 'Customer' && <NavLink to="/loans">Mis préstamos</NavLink>}
        {session?.user.role === 'Admin' && <>
          <NavLink to="/admin/loans">Solicitudes</NavLink>
          <NavLink to="/admin/customers">Clientes</NavLink>
        </>}
      </nav>
      <div className="profile">
        <strong>{session?.user.firstName} {session?.user.lastName}</strong>
        <small>{session?.user.role === 'Admin' ? 'Administrador' : 'Cliente'}</small>
        <button className="link" onClick={() => { logout(); navigate('/login') }}>Cerrar sesión</button>
      </div>
    </aside>
    <main><Outlet /></main>
  </div>
}
