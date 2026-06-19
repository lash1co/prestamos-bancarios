import { Navigate, Outlet, Route, Routes } from 'react-router-dom'
import { useAuth } from './hooks/useAuth'
import { Layout } from './components/Layout'
import { AdminLoansPage } from './pages/AdminLoansPage'
import { CustomersPage } from './pages/CustomersPage'
import { CustomerLoansPage } from './pages/CustomerLoansPage'
import { LoginPage } from './pages/LoginPage'
import { Role } from './models/userModels'

function Guard({ role }: { role?: Role }) {
  const { session } = useAuth()
  if (!session) return <Navigate to="/login" replace />
  if (role && session.user.role !== role) return <Navigate to="/" replace />
  return <Outlet />
}

function Home() {
  const { session } = useAuth()
  return <Navigate to={session?.user.role === 'Admin' ? '/admin/loans' : '/loans'} replace />
}

export default function App() {
  return <Routes>
    <Route path="/login" element={<LoginPage />} />
    <Route element={<Guard />}>
      <Route element={<Layout />}>
        <Route index element={<Home />} />
        <Route element={<Guard role="Customer" />}>
          <Route path="loans" element={<CustomerLoansPage />} />
        </Route>
        <Route element={<Guard role="Admin" />}>
          <Route path="admin/loans" element={<AdminLoansPage />} />
          <Route path="admin/customers" element={<CustomersPage />} />
        </Route>
      </Route>
    </Route>
    <Route path="*" element={<Navigate to="/" replace />} />
  </Routes>
}
