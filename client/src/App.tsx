import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { AuthProvider, useAuth } from './lib/auth'
import { ToastProvider } from './components/ui/Toast'
import { AppLayout } from './layouts/AppLayout'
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
  const { user, loading, error, retry } = useAuth()
  if (loading) {
    return (
      <div className="flex min-h-screen flex-col items-center justify-center gap-2 text-slate-500">
        <p>جاري التحميل...</p>
        <p className="text-xs text-slate-400">جاري الاتصال بالخادم (قد يستغرق دقيقة على Render المجاني)</p>
      </div>
    )
  }
  if (error || !user) {
    return (
      <div className="flex min-h-screen flex-col items-center justify-center gap-3 p-6 text-center">
        <p className="text-lg font-bold text-slate-800">تعذر تشغيل النظام</p>
        <p className="max-w-md text-sm text-red-600">{error ?? 'لم يتم العثور على جلسة'}</p>
        <p className="max-w-md text-xs text-slate-500">افتح https://wdms.onrender.com/api/health أولاً لإيقاظ الـ API، ثم اضغط إعادة المحاولة</p>
        <button type="button" onClick={retry} className="mt-2 rounded-lg bg-teal-600 px-4 py-2 text-sm text-white hover:bg-teal-700">
          إعادة المحاولة
        </button>
      </div>
    )
  }
  if (roles && !roles.includes(user.role as 'Admin' | 'Representative')) return <Navigate to="/" replace />
  return children
}

function AppRoutes() {
  const { loading, isRep } = useAuth()
  if (loading) {
    return (
      <div className="flex min-h-screen flex-col items-center justify-center gap-2 text-slate-500">
        <p>جاري التحميل...</p>
        <p className="text-xs text-slate-400">جاري الاتصال بالخادم...</p>
      </div>
    )
  }

  return (
    <Routes>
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
      <Route path="*" element={<Navigate to="/" replace />} />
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
