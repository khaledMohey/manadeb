import { useEffect, useState } from 'react'
import { NavLink, Outlet, useLocation, useNavigate } from 'react-router-dom'
import {
  LayoutDashboard, Package, ArrowLeftRight, Users, Truck, RotateCcw,
  UserCircle, FileText, Clock, BarChart3, Warehouse,
  Database, Bell, Wallet, Boxes, LogOut, Menu, X,
} from 'lucide-react'
import { cn } from '../lib/utils'
import { useAuth } from '../lib/auth'

const adminNav = [
  { to: '/', label: 'لوحة التحكم', icon: LayoutDashboard },
  { to: '/raw-materials', label: 'مخزن الخامات', icon: Boxes },
  { to: '/products', label: 'مخزن المنتجات', icon: Package },
  { to: '/inventory', label: 'حركة المخزن', icon: ArrowLeftRight },
  { to: '/representatives', label: 'المندوبين', icon: Users },
  { to: '/deliveries', label: 'تسليم البضاعة', icon: Truck },
  { to: '/returns', label: 'المرتجعات', icon: RotateCcw },
  { to: '/customers', label: 'التجار', icon: UserCircle },
  { to: '/invoices', label: 'الفواتير', icon: FileText },
  { to: '/treasury', label: 'خزنة وماليات', icon: Wallet },
  { to: '/attendance', label: 'الحضور', icon: Clock },
  { to: '/reports', label: 'التقارير', icon: BarChart3 },
]

const repNav = [
  { to: '/my-stock', label: 'البضاعة', icon: Package },
  { to: '/invoices', label: 'فواتيري', icon: FileText },
  { to: '/customers', label: 'التجار', icon: UserCircle },
]

const titles: Record<string, string> = {
  '/': 'لوحة التحكم',
  '/raw-materials': 'مخزن الخامات',
  '/products': 'مخزن المنتجات',
  '/inventory': 'حركة المخزن',
  '/representatives': 'المندوبين',
  '/deliveries': 'تسليم البضاعة',
  '/returns': 'المرتجعات',
  '/customers': 'التجار',
  '/invoices': 'الفواتير',
  '/my-stock': 'البضاعة',
  '/treasury': 'خزنة وماليات',
  '/attendance': 'الحضور والانصراف',
  '/reports': 'التقارير والمحاسبة',
}

export function AppLayout() {
  const { pathname } = useLocation()
  const title = titles[pathname] ?? 'WDMS'
  const { user, isAdmin, logout } = useAuth()
  const navigate = useNavigate()
  const nav = isAdmin ? adminNav : repNav
  const [sidebarOpen, setSidebarOpen] = useState(false)

  useEffect(() => {
    setSidebarOpen(false)
  }, [pathname])

  useEffect(() => {
    if (!sidebarOpen) return
    const onKey = (e: KeyboardEvent) => {
      if (e.key === 'Escape') setSidebarOpen(false)
    }
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  }, [sidebarOpen])

  const onLogout = async () => {
    await logout()
    navigate('/login')
  }

  return (
    <div className="relative flex h-screen overflow-hidden app-mesh">
      {sidebarOpen && (
        <button
          type="button"
          aria-label="إغلاق القائمة"
          className="fixed inset-0 z-30 bg-slate-950/50 backdrop-blur-[2px] lg:hidden"
          onClick={() => setSidebarOpen(false)}
        />
      )}

      <aside
        className={cn(
          'fixed inset-y-0 right-0 z-40 flex w-[min(272px,86vw)] flex-col border-l border-white/10 bg-[#0c1222] text-white transition-transform duration-300 ease-out lg:static lg:z-20 lg:w-[272px] lg:shrink-0 lg:translate-x-0',
          sidebarOpen ? 'translate-x-0' : 'translate-x-full lg:translate-x-0'
        )}
      >
        <div className="pointer-events-none absolute inset-0 bg-gradient-to-b from-indigo-950/40 via-transparent to-violet-950/30" />
        <div className="relative flex items-center justify-between gap-3 px-5 py-6 sm:px-6 sm:py-7">
          <div className="flex items-center gap-3">
            <div className="flex h-11 w-11 items-center justify-center rounded-2xl bg-gradient-to-br from-indigo-500 via-violet-500 to-purple-600 shadow-lg shadow-indigo-500/30 ring-1 ring-white/20">
              <Warehouse size={22} strokeWidth={2.2} />
            </div>
            <div>
              <p className="text-lg font-bold tracking-tight">WDMS</p>
              <p className="text-[11px] font-medium text-slate-400">
                {isAdmin ? 'لوحة المدير' : 'حساب المندوب'}
              </p>
            </div>
          </div>
          <button
            type="button"
            className="flex h-9 w-9 items-center justify-center rounded-xl bg-white/5 text-slate-300 transition hover:bg-white/10 lg:hidden"
            onClick={() => setSidebarOpen(false)}
            aria-label="إغلاق القائمة"
          >
            <X size={18} />
          </button>
        </div>

        <nav className="relative flex-1 space-y-0.5 overflow-y-auto px-3 pb-4">
          {nav.map(({ to, label, icon: Icon }) => (
            <NavLink
              key={to}
              to={to}
              end={to === '/'}
              onClick={() => setSidebarOpen(false)}
              className={({ isActive }) =>
                cn(
                  'group flex items-center gap-3 rounded-xl px-4 py-3 text-[13px] font-semibold transition-all duration-200',
                  isActive
                    ? 'sidebar-item-active text-white'
                    : 'text-slate-400 hover:bg-white/5 hover:text-slate-100'
                )
              }
            >
              {({ isActive }) => (
                <>
                  <span className={cn(
                    'flex h-8 w-8 items-center justify-center rounded-lg transition',
                    isActive ? 'bg-indigo-500/30 text-indigo-200' : 'bg-white/5 text-slate-500 group-hover:bg-white/10'
                  )}>
                    <Icon size={17} strokeWidth={2} />
                  </span>
                  {label}
                </>
              )}
            </NavLink>
          ))}
        </nav>

        <div className="relative space-y-2 border-t border-white/10 px-5 py-4">
          <div className="flex items-center gap-2 rounded-xl bg-white/5 px-3 py-2.5 text-[11px] text-slate-400">
            <Database size={14} className="text-emerald-400" />
            <span>قاعدة بيانات محلية SQLite</span>
          </div>
          <button
            type="button"
            onClick={onLogout}
            className="flex w-full items-center justify-center gap-2 rounded-xl bg-white/5 px-3 py-2.5 text-[12px] font-semibold text-slate-300 transition hover:bg-rose-500/20 hover:text-rose-200"
          >
            <LogOut size={14} />
            تسجيل الخروج
          </button>
        </div>
      </aside>

      <div className="flex min-w-0 flex-1 flex-col">
        <header className="glass-panel z-10 flex h-[64px] shrink-0 items-center justify-between gap-3 border-b border-slate-200/60 px-4 sm:h-[68px] sm:px-6 lg:px-8">
          <div className="flex min-w-0 items-center gap-3">
            <button
              type="button"
              className="flex h-10 w-10 shrink-0 items-center justify-center rounded-xl border border-slate-200/80 bg-white text-slate-600 transition hover:border-brand-200 hover:text-brand-600 lg:hidden"
              onClick={() => setSidebarOpen(true)}
              aria-label="فتح القائمة"
            >
              <Menu size={20} />
            </button>
            <div className="min-w-0">
              <p className="hidden text-xs font-semibold uppercase tracking-widest text-brand-600 sm:block">Warehouse Distribution</p>
              <h1 className="truncate text-lg font-bold text-slate-900 sm:text-xl">{title}</h1>
            </div>
          </div>
          <div className="flex shrink-0 items-center gap-2 sm:gap-3">
            <button type="button" className="relative hidden h-10 w-10 items-center justify-center rounded-xl border border-slate-200/80 bg-white text-slate-500 transition hover:border-brand-200 hover:text-brand-600 sm:flex">
              <Bell size={18} />
            </button>
            <div className="flex h-10 items-center gap-2 rounded-xl border border-slate-200/80 bg-white px-2.5 sm:px-3">
              <span className="flex h-7 w-7 items-center justify-center rounded-lg bg-gradient-to-br from-brand-500 to-violet-600 text-xs font-bold text-white">
                {(user?.displayName ?? 'م').slice(0, 1)}
              </span>
              <div className="hidden leading-tight sm:block">
                <p className="text-sm font-semibold text-slate-700">{user?.displayName}</p>
                <p className="text-[10px] text-slate-400">{isAdmin ? 'Admin' : 'مندوب'}</p>
              </div>
            </div>
          </div>
        </header>

        <main className="flex-1 overflow-y-auto p-4 sm:p-6 lg:p-8">
          <div className="animate-fade-up mx-auto max-w-[1400px]">
            <Outlet />
          </div>
        </main>
      </div>
    </div>
  )
}
