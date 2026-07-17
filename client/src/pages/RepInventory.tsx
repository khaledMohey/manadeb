import { useEffect, useState } from 'react'
import { Briefcase, Package, RefreshCw, Wallet } from 'lucide-react'
import { getData } from '../lib/api'
import { useAuth } from '../lib/auth'
import type { Product, RepresentativeStock } from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Table, Th, Td } from '../components/ui/Table'
import { Badge } from '../components/ui/Badge'
import { formatMoney } from '../lib/utils'
import { StatCard } from '../components/ui/StatCard'

export function RepInventory() {
  const { user } = useAuth()
  const [myStock, setMyStock] = useState<RepresentativeStock[]>([])
  const [warehouse, setWarehouse] = useState<Product[]>([])
  const [loading, setLoading] = useState(true)
  const [err, setErr] = useState('')

  const load = async () => {
    if (!user?.representativeId) {
      setErr('حساب المندوب غير مرتبط بمندوب')
      setLoading(false)
      return
    }
    setLoading(true)
    setErr('')
    try {
      const [stock, products] = await Promise.all([
        getData<RepresentativeStock[]>(`/representatives/${user.representativeId}/stock`),
        getData<Product[]>('/products'),
      ])
      setMyStock(stock)
      setWarehouse(products)
    } catch (e: unknown) {
      setErr(e instanceof Error ? e.message : 'خطأ في التحميل')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { load() }, [user?.representativeId])

  const myQty = myStock.reduce((s, x) => s + x.quantity, 0)
  const myTotalValue = myStock.reduce((s, x) => s + x.quantity * x.salePrice, 0)
  const warehouseQty = warehouse.reduce((s, x) => s + x.currentQuantity, 0)

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <p className="text-sm text-slate-500">مرحباً {user?.displayName}</p>
          <h2 className="text-lg font-bold text-slate-900">متابعة البضاعة</h2>
        </div>
        <Button variant="secondary" onClick={load} disabled={loading}>
          <RefreshCw size={16} />
          {loading ? 'جاري التحديث...' : 'تحديث'}
        </Button>
      </div>

      {err && <Card className="border-red-200 bg-red-50/80"><p className="text-red-700">{err}</p></Card>}

      <div className="grid gap-4 md:grid-cols-3">
        <StatCard title="إجمالي قيمة البضاعة معاك" value={myTotalValue} icon={Wallet} accent="amber" />
        <StatCard title="إجمالي الكمية معاك" value={`${myQty}`} icon={Briefcase} accent="indigo" />
        <StatCard title="إجمالي كمية المخزن العام" value={`${warehouseQty}`} icon={Package} accent="emerald" />
      </div>

      <Card className="border-amber-200/80 bg-gradient-to-br from-amber-50/90 via-white to-white">
        <CardTitle subtitle={`${myStock.length} دفعة — كل دفعة بسعر بيعها`}>
          ملخص البضاعة بالدفعات
        </CardTitle>
        {loading ? (
          <p className="py-6 text-center text-slate-400">جاري التحميل...</p>
        ) : myStock.length === 0 ? (
          <p className="py-6 text-center text-slate-400">مفيش بضاعة معاك حالياً</p>
        ) : (
          <>
            <div className="mb-5 flex flex-wrap items-end justify-between gap-3 rounded-xl border border-amber-200/60 bg-white/80 px-4 py-3">
              <div>
                <p className="text-sm font-semibold text-slate-500">إجمالي سعر البضاعة اللي معاك</p>
                <p className="mt-1 text-2xl font-bold text-amber-700">{formatMoney(myTotalValue)}</p>
              </div>
              <p className="text-sm text-slate-500">{myQty} قطعة في {myStock.length} دفعة</p>
            </div>
            <div className="space-y-2">
              {myStock.map((s) => {
                const lineValue = s.quantity * s.salePrice
                return (
                  <div
                    key={s.id}
                    className="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-slate-100 bg-white/90 px-4 py-3"
                  >
                    <div className="min-w-0">
                      <p className="font-semibold text-slate-900">{s.productName}</p>
                      <p className="mt-0.5 font-mono text-xs text-slate-500">
                        {s.batchNumber ? `دفعة ${s.batchNumber}` : 'دفعة غير محددة'}
                        <span className="mx-2 text-slate-300">·</span>
                        {s.productCode}
                      </p>
                    </div>
                    <div className="flex flex-wrap items-center gap-4 text-sm">
                      <span className="font-bold text-brand-700">{s.quantity} {s.unit}</span>
                      <span className="text-slate-500">
                        سعر البيع: <b className="text-slate-800">{formatMoney(s.salePrice)}</b>
                      </span>
                      <span className="font-bold text-amber-700">{formatMoney(lineValue)}</span>
                    </div>
                  </div>
                )
              })}
            </div>
          </>
        )}
      </Card>

      <div className="grid gap-6 xl:grid-cols-2">
        <Card>
          <CardTitle subtitle={`${myStock.length} صنف — البضاعة اللي الأدمن سلّمهالك`}>
            البضاعة اللي معاك
          </CardTitle>
          <Table>
            <thead>
              <tr>
                <Th>كود</Th>
                <Th>المنتج</Th>
                <Th>الدفعة</Th>
                <Th>الكمية</Th>
                <Th>تكلفة</Th>
                <Th>سعر البيع</Th>
                <Th>قيمة الدفعة</Th>
              </tr>
            </thead>
            <tbody>
              {loading ? (
                <tr><Td colSpan={7} className="py-8 text-center text-slate-400">جاري التحميل...</Td></tr>
              ) : myStock.length === 0 ? (
                <tr><Td colSpan={7} className="py-8 text-center text-slate-400">مفيش بضاعة معاك حالياً</Td></tr>
              ) : myStock.map((s) => (
                <tr key={s.id} className="hover:bg-slate-50">
                  <Td className="font-mono text-xs">{s.productCode}</Td>
                  <Td className="font-medium">{s.productName}</Td>
                  <Td className="font-mono text-xs text-slate-500">{s.batchNumber ?? '—'}</Td>
                  <Td className="font-bold text-brand-700">{s.quantity} {s.unit}</Td>
                  <Td>{formatMoney(s.unitCost)}</Td>
                  <Td className="font-semibold">{formatMoney(s.salePrice)}</Td>
                  <Td className="font-bold text-amber-700">{formatMoney(s.quantity * s.salePrice)}</Td>
                </tr>
              ))}
            </tbody>
          </Table>
        </Card>

        <Card>
          <CardTitle subtitle={`${warehouse.length} منتج — للعرض فقط`}>
            المخزن العام للمنتجات
          </CardTitle>
          <Table>
            <thead>
              <tr>
                <Th>كود</Th>
                <Th>المنتج</Th>
                <Th>الكمية</Th>
                <Th>سعر البيع</Th>
                <Th>الحالة</Th>
              </tr>
            </thead>
            <tbody>
              {loading ? (
                <tr><Td colSpan={5} className="py-8 text-center text-slate-400">جاري التحميل...</Td></tr>
              ) : warehouse.length === 0 ? (
                <tr><Td colSpan={5} className="py-8 text-center text-slate-400">المخزن فاضي</Td></tr>
              ) : warehouse.map((p) => (
                <tr key={p.id} className="hover:bg-slate-50">
                  <Td className="font-mono text-xs">{p.code}</Td>
                  <Td className="font-medium">{p.name}</Td>
                  <Td className="font-bold">{p.currentQuantity} {p.unit}</Td>
                  <Td>{formatMoney(p.salePrice)}</Td>
                  <Td>
                    {p.isLowStock
                      ? <Badge variant="warning">ناقص</Badge>
                      : <Badge variant="success">متاح</Badge>}
                  </Td>
                </tr>
              ))}
            </tbody>
          </Table>
        </Card>
      </div>
    </div>
  )
}
