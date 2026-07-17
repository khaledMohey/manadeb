import { useState } from 'react'
import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer,
  PieChart, Pie, Cell, Legend,
} from 'recharts'
import { getData, postData } from '../lib/api'
import { useToast } from '../components/ui/Toast'
import type {
  ProfitLoss, SalesReport, InventoryMovement, ReportsChart, RepSettlementReport,
} from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Input } from '../components/ui/Input'
import { Table, Th, Td } from '../components/ui/Table'
import { Badge } from '../components/ui/Badge'
import { formatMoney, formatDate } from '../lib/utils'

const COLORS = ['#4f46e5', '#10b981', '#f59e0b', '#ef4444', '#8b5cf6', '#06b6d4']

type Tab = 'profit' | 'sales' | 'inventory' | 'reps' | 'expense'

export function Reports() {
  const toast = useToast()
  const [from, setFrom] = useState(() => new Date(Date.now() - 30 * 86400000).toISOString().slice(0, 10))
  const [to, setTo] = useState(() => new Date().toISOString().slice(0, 10))
  const [tab, setTab] = useState<Tab>('profit')
  const [loading, setLoading] = useState(false)

  const [pl, setPl] = useState<ProfitLoss | null>(null)
  const [sales, setSales] = useState<SalesReport[]>([])
  const [inventory, setInventory] = useState<InventoryMovement[]>([])
  const [charts, setCharts] = useState<ReportsChart | null>(null)
  const [settlements, setSettlements] = useState<RepSettlementReport[]>([])
  const [expandedId, setExpandedId] = useState<number | null>(null)

  const [expDesc, setExpDesc] = useState('')
  const [expAmount, setExpAmount] = useState(0)
  const [expCategory, setExpCategory] = useState('عام')
  const [savingExpense, setSavingExpense] = useState(false)

  const params = { from, to }

  const loadAll = async () => {
    setLoading(true)
    try {
      const [plR, salesR, invR, chartR, repR] = await Promise.all([
        getData<ProfitLoss>('/reports/profit-loss', params),
        getData<SalesReport[]>('/reports/sales', params),
        getData<InventoryMovement[]>('/reports/inventory', params),
        getData<ReportsChart>('/reports/charts', params),
        getData<RepSettlementReport[]>('/reports/rep-settlements', params),
      ])
      setPl(plR)
      setSales(salesR)
      setInventory(invR)
      setCharts(chartR)
      setSettlements(repR)
      toast.success('تم تحميل التقارير')
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'خطأ في التحميل')
    } finally {
      setLoading(false)
    }
  }

  const saveExpense = async () => {
    if (savingExpense) return
    setSavingExpense(true)
    try {
      await postData('/reports/expenses', {
        description: expDesc,
        amount: expAmount,
        category: expCategory,
        expenseDate: new Date().toISOString(),
      })
      toast.success('تم حفظ المصروف')
      setExpDesc('')
      setExpAmount(0)
      await loadAll()
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'حدث خطأ')
    } finally {
      setSavingExpense(false)
    }
  }

  const tabs: { id: Tab; label: string }[] = [
    { id: 'profit', label: 'الأرباح والرسوم' },
    { id: 'sales', label: 'المبيعات والتحصيل' },
    { id: 'inventory', label: 'حركة المخزن' },
    { id: 'reps', label: 'فواتير المندوبين' },
    { id: 'expense', label: 'تسجيل مصروف' },
  ]

  return (
    <div className="space-y-6">
      <Card>
        <div className="flex flex-wrap items-end gap-3">
          <Input label="من تاريخ" type="date" value={from} onChange={(e) => setFrom(e.target.value)} />
          <Input label="إلى تاريخ" type="date" value={to} onChange={(e) => setTo(e.target.value)} />
          <Button onClick={loadAll} loading={loading}>
            {loading ? 'جاري التحميل...' : 'تحميل كل التقارير'}
          </Button>
        </div>
        
        
        <div className="mt-4 flex flex-wrap gap-2 border-t border-slate-100 pt-4">
          {tabs.map((t) => (
            <button
              key={t.id}
              type="button"
              onClick={() => setTab(t.id)}
              className={`rounded-xl px-4 py-2 text-sm font-semibold transition ${
                tab === t.id
                  ? 'bg-gradient-to-r from-brand-600 to-violet-600 text-white shadow-md'
                  : 'bg-slate-100 text-slate-600 hover:bg-slate-200'
              }`}
            >
              {t.label}
            </button>
          ))}
        </div>
      </Card>

      {tab === 'profit' && pl && (
        <>
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-5">
            {[
              ['إجمالي المبيعات', pl.totalSales, 'indigo'],
              ['مبيعات عملاء', pl.customerSales, 'violet'],
              ['مبيعات مندوبين', pl.repSales, 'emerald'],
              ['التكلفة', pl.totalCost, 'amber'],
              ['صافي الربح', pl.netProfit, pl.netProfit >= 0 ? 'emerald' : 'rose'],
            ].map(([label, val, color]) => (
              <Card key={label as string}>
                <p className="text-xs font-semibold text-slate-500">{label}</p>
                <p className={`mt-2 text-xl font-bold text-${color}-600`}>{formatMoney(val as number)}</p>
              </Card>
            ))}
          </div>
          {charts && charts.salesByDay.length > 0 && (
            <div className="grid gap-6 lg:grid-cols-2">
              <Card>
                <CardTitle>المبيعات يومياً</CardTitle>
                <div className="h-72">
                  <ResponsiveContainer width="100%" height="100%">
                    <BarChart data={charts.salesByDay}>
                      <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" />
                      <XAxis dataKey="label" tick={{ fontSize: 11 }} />
                      <YAxis tick={{ fontSize: 11 }} />
                      <Tooltip formatter={(v) => formatMoney(Number(v ?? 0))} />
                      <Bar dataKey="value" fill="#4f46e5" radius={[6, 6, 0, 0]} />
                    </BarChart>
                  </ResponsiveContainer>
                </div>
              </Card>
              <Card>
                <CardTitle>المبيعات حسب المصدر</CardTitle>
                <div className="h-72">
                  <ResponsiveContainer width="100%" height="100%">
                    <PieChart>
                      <Pie data={charts.salesBySource} dataKey="value" nameKey="label" cx="50%" cy="50%" outerRadius={100} label>
                        {charts.salesBySource.map((_, i) => (
                          <Cell key={i} fill={COLORS[i % COLORS.length]} />
                        ))}
                      </Pie>
                      <Tooltip formatter={(v) => formatMoney(Number(v ?? 0))} />
                      <Legend />
                    </PieChart>
                  </ResponsiveContainer>
                </div>
              </Card>
            </div>
          )}
        </>
      )}

      {tab === 'sales' && (
        <Card>
          <CardTitle subtitle={`${sales.length} حركة`}>المبيعات والتحصيلات</CardTitle>
          <Table>
            <thead>
              <tr><Th>التاريخ</Th><Th>النوع</Th><Th>العميل/المندوب</Th><Th>المرجع</Th><Th>المبلغ</Th></tr>
            </thead>
            <tbody>
              {sales.length === 0 ? (
                <tr><Td colSpan={5} className="text-center text-slate-400 py-8">لا توجد بيانات في الفترة</Td></tr>
              ) : sales.map((s, i) => (
                <tr key={i}>
                  <Td>{formatDate(s.date)}</Td>
                  <Td><Badge variant={s.source.includes('تحصيل') ? 'success' : 'default'}>{s.source}</Badge></Td>
                  <Td className="font-medium">{s.customerOrRep}</Td>
                  <Td className="text-slate-500">{s.reference ?? '—'}</Td>
                  <Td className="font-bold">{formatMoney(s.amount)}</Td>
                </tr>
              ))}
            </tbody>
          </Table>
        </Card>
      )}

      {tab === 'inventory' && (
        <Card>
          <CardTitle subtitle={`${inventory.length} حركة`}>حركة المخزن</CardTitle>
          <Table>
            <thead>
              <tr><Th>التاريخ</Th><Th>المنتج</Th><Th>النوع</Th><Th>الكمية</Th><Th>قبل</Th><Th>بعد</Th><Th>مرجع</Th></tr>
            </thead>
            <tbody>
              {inventory.map((m, i) => (
                <tr key={i}>
                  <Td>{formatDate(m.date)}</Td>
                  <Td>{m.productName}</Td>
                  <Td><Badge>{m.type}</Badge></Td>
                  <Td>{m.quantity}</Td>
                  <Td>{m.before}</Td>
                  <Td>{m.after}</Td>
                  <Td>{m.reference ?? '—'}</Td>
                </tr>
              ))}
            </tbody>
          </Table>
        </Card>
      )}

      {tab === 'reps' && (
        <div className="space-y-4">
          {settlements.length === 0 ? (
            <Card><p className="text-center text-slate-400 py-8">لا توجد تسليمات في الفترة — أنشئ إذن تسليم ثم سوِّه</p></Card>
          ) : settlements.map((s) => (
            <Card key={s.deliveryId}>
              <div
                className="flex cursor-pointer flex-wrap items-center justify-between gap-4"
                onClick={() => setExpandedId(expandedId === s.deliveryId ? null : s.deliveryId)}
              >
                <div>
                  <p className="font-bold text-slate-900">{s.deliveryNumber} — {s.representativeName}</p>
                  <p className="text-sm text-slate-500">تسليم: {formatDate(s.deliveryDate)} {s.settlementDate && `| تسوية: ${formatDate(s.settlementDate)}`}</p>
                </div>
                <div className="flex flex-wrap gap-4 text-sm">
                  <span>أخذ: <b>{formatMoney(s.totalDelivered)}</b></span>
                  <span>باع: <b className="text-emerald-600">{formatMoney(s.soldValue)}</b></span>
                  <span>رجع: <b>{formatMoney(s.returnedValue)}</b></span>
                  <span>حصل: <b className="text-brand-600">{formatMoney(s.collectedAmount)}</b></span>
                  <span>متبقي: <b className="text-rose-600">{formatMoney(s.remainingOnRep)}</b></span>
                  <Badge variant={s.status === 'Settled' ? 'success' : 'warning'}>{s.status}</Badge>
                </div>
              </div>
              {expandedId === s.deliveryId && (
                <Table>
                  <thead>
                    <tr><Th>المنتج</Th><Th>مسلم</Th><Th>مرتجع</Th><Th>مباع</Th><Th>السعر</Th><Th>الإجمالي</Th></tr>
                  </thead>
                  <tbody>
                    {s.lines.map((l, i) => (
                      <tr key={i}>
                        <Td className="font-medium">{l.productName}</Td>
                        <Td>{l.deliveredQty}</Td>
                        <Td>{l.returnedQty}</Td>
                        <Td className="font-semibold text-emerald-700">{l.soldQty}</Td>
                        <Td>{formatMoney(l.unitPrice)}</Td>
                        <Td className="font-bold">{formatMoney(l.lineTotal)}</Td>
                      </tr>
                    ))}
                  </tbody>
                </Table>
              )}
            </Card>
          ))}
        </div>
      )}

      {tab === 'expense' && (
        <Card className="max-w-lg">
          <CardTitle>تسجيل مصروف (يظهر في تقرير الأرباح)</CardTitle>
          <div className="space-y-3">
            <Input label="الوصف" value={expDesc} onChange={(e) => setExpDesc(e.target.value)} />
            <Input label="المبلغ" type="number" value={expAmount || ''} onChange={(e) => setExpAmount(+e.target.value)} />
            <Input label="التصنيف" value={expCategory} onChange={(e) => setExpCategory(e.target.value)} />
            <Button onClick={saveExpense} loading={savingExpense}>{savingExpense ? 'جاري الحفظ...' : 'حفظ المصروف'}</Button>
          </div>
        </Card>
      )}
    </div>
  )
}
