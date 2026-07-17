import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { AuthProvider, useAuth } from './lib/auth'
import { ToastProvider } from './components/ui/Toast'
import { AppLayout } from './layouts/AppLayout'
import { Login } from './pages/Login'
import { Dashboard } from './pages/Dashboard'
import { ProductsWarehouse } from './pages/ProductsWarehouse'
import { RawMaterials } from './pages/RawMaterials'
import { Inventory } from './pages/Inventory'
import { Representatives } from './pages/Representatives'
import { Deliveries } from './pages/Deliveries'
import { Returns } from './pages/Returns'
import { Merchants } from './pages/Merchants'
import { Invoices } from './pages/Invoices'
import { RepInventory } from './pages/RepInventory'
import { Attendance } from './pages/Attendance'
import { Reports } from './pages/Reports'
import { Treasury } from './pages/Treasury'
import type { ReactNode } from 'react'

const qc = new QueryClient()

function Protected({ children, roles }: { children: ReactNode; roles?: Array<'Admin' | 'Representative'> }) {
  const { user, loading } = useAuth()
  if (loading) return <div className="flex min-h-screen items-center justify-center text-slate-500">جاري التحميل...</div>
  if (!user) return <Navigate to="/login" replace />
  if (roles && !roles.includes(user.role as 'Admin' | 'Representative')) return <Navigate to="/" replace />
  return children
}

function AppRoutes() {
  const { user, loading, isRep } = useAuth()
  if (loading) return <div className="flex min-h-screen items-center justify-center text-slate-500">جاري التحميل...</div>

  return (
    <Routes>
      <Route path="/login" element={user ? <Navigate to="/" replace /> : <Login />} />
      <Route
        element={
          <Protected>
            <AppLayout />
          </Protected>
        }
      >
        <Route index element={isRep ? <Navigate to="/my-stock" replace /> : <Dashboard />} />
        <Route path="raw-materials" element={<Protected roles={['Admin']}><RawMaterials /></Protected>} />
        <Route path="products" element={<Protected roles={['Admin']}><ProductsWarehouse /></Protected>} />
        <Route path="inventory" element={<Protected roles={['Admin']}><Inventory /></Protected>} />
        <Route path="representatives" element={<Protected roles={['Admin']}><Representatives /></Protected>} />
        <Route path="deliveries" element={<Protected roles={['Admin']}><Deliveries /></Protected>} />
        <Route path="returns" element={<Protected roles={['Admin']}><Returns /></Protected>} />
        <Route path="my-stock" element={<Protected roles={['Representative']}><RepInventory /></Protected>} />
        <Route path="customers" element={<Protected roles={['Admin', 'Representative']}><Merchants /></Protected>} />
        <Route path="invoices" element={<Protected roles={['Admin', 'Representative']}><Invoices /></Protected>} />
        <Route path="treasury" element={<Protected roles={['Admin']}><Treasury /></Protected>} />
        <Route path="attendance" element={<Protected roles={['Admin']}><Attendance /></Protected>} />
        <Route path="reports" element={<Protected roles={['Admin']}><Reports /></Protected>} />
      </Route>
      <Route path="*" element={<Navigate to={user ? '/' : '/login'} replace />} />
    </Routes>
  )
}

export default function App() {
  return (
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <ToastProvider>
          <BrowserRouter>
            <AppRoutes />
          </BrowserRouter>
        </ToastProvider>
      </AuthProvider>
    </QueryClientProvider>
  )
}
