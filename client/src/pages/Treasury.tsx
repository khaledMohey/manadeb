import { useEffect, useMemo, useState } from 'react'
import { ArrowDownCircle, ArrowUpCircle, Banknote, ReceiptText, RefreshCw, Wallet } from 'lucide-react'
import { getData, postData } from '../lib/api'
import { useToast } from '../components/ui/Toast'
import type { ProfitLoss, SalesReport } from '../types'
import { Button } from '../components/ui/Button'
import { Card, CardTitle } from '../components/ui/Card'
import { Input } from '../components/ui/Input'
import { StatCard } from '../components/ui/StatCard'
import { Table, Td, Th } from '../components/ui/Table'
import { Badge } from '../components/ui/Badge'
import { formatDate, formatMoney } from '../lib/utils'

export function Treasury() {
  const toast = useToast()
  const [from, setFrom] = useState(() => new Date(Date.now() - 30 * 86400000).toISOString().slice(0, 10))
  const [to, setTo] = useState(() => new Date().toISOString().slice(0, 10))
  const [profitLoss, setProfitLoss] = useState<ProfitLoss | null>(null)
  const [sales, setSales] = useState<SalesReport[]>([])
  const [expenseDesc, setExpenseDesc] = useState('')
  const [expenseAmount, setExpenseAmount] = useState(0)
  const [expenseCategory, setExpenseCategory] = useState('خزنة')
  const [loading, setLoading] = useState(false)
  const [saving, setSaving] = useState(false)

  const params = { from, to }

  const load = async () => {
    setLoading(true)
    try {
      const [pl, salesRows] = await Promise.all([
        getData<ProfitLoss>('/reports/profit-loss', params),
        getData<SalesReport[]>('/reports/sales', params),
      ])
      setProfitLoss(pl)
      setSales(salesRows)
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'خطأ في تحميل الخزنة')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { load() }, [])

  const totals = useMemo(() => {
    const incoming = sales.reduce((sum, row) => sum + row.amount, 0)
    const expenses = profitLoss?.totalExpenses ?? 0
    return {
      incoming,
      expenses,
      balance: incoming - expenses,
      grossProfit: profitLoss?.grossProfit ?? 0,
      netProfit: profitLoss?.netProfit ?? 0,
    }
  }, [profitLoss, sales])

  const saveExpense = async () => {
    if (saving) return
    setSaving(true)
    try {
      await postData('/reports/expenses', {
        description: expenseDesc,
        amount: expenseAmount,
        category: expenseCategory,
        expenseDate: new Date().toISOString(),
      })
      toast.success('تم حفظ المصروف وتحديث الخزنة')
      setExpenseDesc('')
      setExpenseAmount(0)
      await load()
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'خطأ في حفظ المصروف')
    } finally {
      setSaving(false)
    }
  }

  return (
    <div className="space-y-6">
      <Card>
        <div className="flex flex-wrap items-end justify-between gap-3">
          <div className="flex flex-wrap items-end gap-3">
            <Input label="من تاريخ" type="date" value={from} onChange={(e) => setFrom(e.target.value)} />
            <Input label="إلى تاريخ" type="date" value={to} onChange={(e) => setTo(e.target.value)} />
            <Button onClick={load} loading={loading}>
              <RefreshCw size={16} />
              {loading ? 'جاري التحميل...' : 'تحديث الخزنة'}
            </Button>
          </div>
          <p className="text-sm text-slate-500">حسابات الفترة المختارة من المبيعات والمصروفات المسجلة</p>
        </div>
        </Card>

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-5">
        <StatCard title="داخل الخزنة" value={totals.incoming} icon={ArrowDownCircle} accent="emerald" />
        <StatCard title="خارج الخزنة" value={totals.expenses} icon={ArrowUpCircle} accent="rose" />
        <StatCard title="رصيد الخزنة" value={totals.balance} icon={Wallet} accent={totals.balance >= 0 ? 'indigo' : 'rose'} />
        <StatCard title="مجمل الربح" value={totals.grossProfit} icon={Banknote} accent="amber" />
        <StatCard title="صافي الربح" value={totals.netProfit} icon={ReceiptText} accent={totals.netProfit >= 0 ? 'emerald' : 'rose'} />
      </div>

      <div className="grid gap-6 lg:grid-cols-3">
        <Card className="lg:col-span-2">
          <CardTitle subtitle={`${sales.length} حركة في الفترة`}>حركات الخزنة</CardTitle>
          <Table>
            <thead>
              <tr><Th>التاريخ</Th><Th>النوع</Th><Th>الطرف</Th><Th>المرجع</Th><Th>المبلغ</Th></tr>
            </thead>
            <tbody>
              {sales.length === 0 ? (
                <tr><Td colSpan={5} className="py-8 text-center text-slate-400">لا توجد حركات مالية في الفترة</Td></tr>
              ) : sales.map((row, i) => (
                <tr key={`${row.date}-${row.reference ?? i}`} className="hover:bg-slate-50">
                  <Td>{formatDate(row.date)}</Td>
                  <Td><Badge variant={row.source.includes('تحصيل') ? 'success' : 'default'}>{row.source}</Badge></Td>
                  <Td className="font-medium">{row.customerOrRep || '—'}</Td>
                  <Td className="text-slate-500">{row.reference ?? '—'}</Td>
                  <Td className="font-bold text-emerald-700">{formatMoney(row.amount)}</Td>
                </tr>
              ))}
            </tbody>
          </Table>
        </Card>

        <Card>
          <CardTitle subtitle="يخصم من صافي الربح والخزنة">تسجيل مصروف</CardTitle>
          <div className="space-y-3">
            <Input label="الوصف" value={expenseDesc} onChange={(e) => setExpenseDesc(e.target.value)} />
            <Input label="المبلغ" type="number" value={expenseAmount || ''} onChange={(e) => setExpenseAmount(+e.target.value)} />
            <Input label="التصنيف" value={expenseCategory} onChange={(e) => setExpenseCategory(e.target.value)} />
            <Button onClick={saveExpense} loading={saving} className="w-full">
              <ReceiptText size={16} />
              {saving ? 'جاري الحفظ...' : 'حفظ المصروف'}
            </Button>
          </div>
        </Card>
      </div>
    </div>
  )
}
