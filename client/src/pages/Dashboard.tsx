import { useEffect, useState } from 'react'
import { TrendingUp, Wallet, Users, AlertTriangle, Truck, Banknote, Sparkles } from 'lucide-react'
import { getData } from '../lib/api'
import type { Dashboard as DashboardData } from '../types'
import { StatCard } from '../components/ui/StatCard'
import { Card, CardTitle } from '../components/ui/Card'
import { Table, Th, Td } from '../components/ui/Table'
import { Badge } from '../components/ui/Badge'
import { Button } from '../components/ui/Button'

export function Dashboard() {
  const [data, setData] = useState<DashboardData | null>(null)
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(true)

  const load = () => {
    setLoading(true)
    getData<DashboardData>('/dashboard')
      .then(setData)
      .catch((e) => setError(e.message))
      .finally(() => setLoading(false))
  }

  useEffect(() => { load() }, [])

  if (error) {
    return (
      <Card className="border-red-200 bg-red-50/80">
        <p className="font-semibold text-red-800">{error}</p>
        <Button className="mt-4" variant="secondary" onClick={load}>إعادة المحاولة</Button>
      </Card>
    )
  }

  return (
    <div className="space-y-8">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <div className="flex items-center gap-3">
          <div className="flex h-12 w-12 items-center justify-center rounded-2xl bg-gradient-to-br from-brand-500 to-violet-600 text-white shadow-lg shadow-brand-500/25">
            <Sparkles size={22} />
          </div>
          <div>
            <p className="text-sm text-slate-500">مرحباً بك</p>
            <p className="text-lg font-bold text-slate-900">ملخص أداء اليوم</p>
          </div>
        </div>
        <Button variant="secondary" onClick={load} disabled={loading}>
          {loading ? 'جاري التحديث...' : 'تحديث البيانات'}
        </Button>
      </div>

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3 2xl:grid-cols-6">
        <StatCard title="مبيعات اليوم" value={data?.totalSalesToday ?? 0} icon={TrendingUp} accent="indigo" delay={0} />
        <StatCard title="تحصيلات اليوم" value={data?.totalCollectionsToday ?? 0} icon={Wallet} accent="emerald" delay={50} />
        <StatCard title="أرباح اليوم" value={data?.totalProfitToday ?? 0} icon={Banknote} accent="amber" delay={100} />
        <StatCard title="مندوبين نشطين" value={data?.activeRepresentatives ?? 0} icon={Users} accent="indigo" delay={150} />
        <StatCard title="تسليمات مفتوحة" value={data?.openDeliveriesCount ?? 0} icon={Truck} accent="rose" delay={200} />
        <StatCard title="مديونيات العملاء" value={data?.totalCustomerDebt ?? 0} icon={AlertTriangle} accent="amber" delay={250} />
      </div>

      <Card>
        <CardTitle subtitle={data ? `${data.lowStockProductsCount} منتج يحتاج إعادة طلب` : undefined}>
          تنبيهات المخزن
        </CardTitle>
        {loading ? (
          <div className="space-y-3">
            {[1, 2, 3].map((i) => (
              <div key={i} className="h-12 animate-pulse rounded-xl bg-slate-100" />
            ))}
          </div>
        ) : (
          <Table>
            <thead>
              <tr>
                <Th>الكود</Th>
                <Th>المنتج</Th>
                <Th>الكمية</Th>
                <Th>الحد الأدنى</Th>
                <Th>الحالة</Th>
              </tr>
            </thead>
            <tbody>
              {!data?.lowStockProducts.length ? (
                <tr><Td colSpan={5} className="py-8 text-center text-slate-400">لا توجد تنبيهات — المخزن بحالة جيدة</Td></tr>
              ) : (
                data.lowStockProducts.map((p) => (
                  <tr key={p.id} className="transition hover:bg-slate-50/80">
                    <Td><span className="font-mono text-xs text-slate-500">{p.code}</span></Td>
                    <Td className="font-semibold text-slate-800">{p.name}</Td>
                    <Td>{p.currentQuantity} {p.unit}</Td>
                    <Td>{p.minimumStock}</Td>
                    <Td><Badge variant="warning">ناقص</Badge></Td>
                  </tr>
                ))
              )}
            </tbody>
          </Table>
        )}
      </Card>
    </div>
  )
}
