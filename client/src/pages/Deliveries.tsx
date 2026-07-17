import { useEffect, useMemo, useState, Fragment } from 'react'
import { ChevronDown, ChevronUp, Plus, Trash2 } from 'lucide-react'
import { getData, postData } from '../lib/api'
import { useAction } from '../lib/useAction'
import type { Delivery, Product, Representative } from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Input, Select } from '../components/ui/Input'
import { Table, Th, Td } from '../components/ui/Table'
import { Badge } from '../components/ui/Badge'
import { formatDate, formatMoney } from '../lib/utils'

type CartLine = {
  productId: number
  productName: string
  quantity: number
  unitPrice: number
}

export function Deliveries() {
  const { loading, run } = useAction()
  const [deliveries, setDeliveries] = useState<Delivery[]>([])
  const [reps, setReps] = useState<Representative[]>([])
  const [products, setProducts] = useState<Product[]>([])
  const [repId, setRepId] = useState('')
  const [productId, setProductId] = useState('')
  const [qty, setQty] = useState(1)
  const [cart, setCart] = useState<CartLine[]>([])
  const [expandedId, setExpandedId] = useState<number | null>(null)
  const [filterRepId, setFilterRepId] = useState('')
  const [err, setErr] = useState('')

  const load = async () => {
    const data = await getData<Delivery[]>('/deliveries', filterRepId ? { representativeId: +filterRepId } : undefined)
    setDeliveries(data)
  }

  useEffect(() => {
    load().catch((e) => setErr(e.message))
    getData<Representative[]>('/representatives').then(setReps)
    getData<Product[]>('/products').then(setProducts)
  }, [])

  useEffect(() => {
    load().catch((e) => setErr(e.message))
  }, [filterRepId])

  const selectedProduct = products.find((p) => p.id === +productId)

  const addLine = () => {
    if (!selectedProduct || qty <= 0) return
    if (selectedProduct.currentQuantity < qty) {
      setErr(`الكمية غير كافية للمنتج ${selectedProduct.name} (المتاح: ${selectedProduct.currentQuantity})`)
      return
    }
    setErr('')
    const existing = cart.find((c) => c.productId === selectedProduct.id)
    if (existing) {
      setCart(cart.map((c) =>
        c.productId === selectedProduct.id
          ? { ...c, quantity: c.quantity + qty }
          : c
      ))
    } else {
      setCart([...cart, {
        productId: selectedProduct.id,
        productName: selectedProduct.name,
        quantity: qty,
        unitPrice: selectedProduct.salePrice,
      }])
    }
    setQty(1)
  }

  const create = () => run(async () => {
    setErr('')
    await postData('/deliveries', {
      representativeId: +repId,
      items: cart.map((c) => ({
        productId: c.productId,
        productName: c.productName,
        quantity: c.quantity,
        unitPrice: c.unitPrice,
        totalPrice: c.quantity * c.unitPrice,
      })),
    })
    setCart([])
    setProductId('')
    await load()
    getData<Product[]>('/products').then(setProducts)
  }, 'تم إنشاء إذن التسليم وخصم الكميات من مخزن المنتجات')

  const byRep = useMemo(() => {
    const map = new Map<number, { name: string; deliveries: Delivery[]; totalQty: number; totalValue: number }>()
    for (const d of deliveries) {
      const current = map.get(d.representativeId) ?? {
        name: d.representativeName,
        deliveries: [],
        totalQty: 0,
        totalValue: 0,
      }
      current.deliveries.push(d)
      current.totalQty += d.items.reduce((s, i) => s + i.quantity, 0)
      current.totalValue += d.totalValue
      map.set(d.representativeId, current)
    }
    return [...map.entries()]
  }, [deliveries])

  return (
    <div className="space-y-6">
      <Card>
        <CardTitle subtitle="التسليم يخصم من الدفعات بترتيب الإدخال (FIFO) وبسعر كل دفعة">إذن تسليم جديد</CardTitle>
        <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-5">
          <Select label="المندوب" value={repId} onChange={(e) => setRepId(e.target.value)}>
            <option value="">اختر المندوب</option>
            {reps.map((r) => <option key={r.id} value={r.id}>{r.name}</option>)}
          </Select>
          <Select label="المنتج (من المخزن)" value={productId} onChange={(e) => setProductId(e.target.value)}>
            <option value="">اختر منتجاً</option>
            {products.map((p) => (
              <option key={p.id} value={p.id}>
                {p.name} (متاح: {p.currentQuantity} {p.unit})
              </option>
            ))}
          </Select>
          <Input label="الكمية" type="number" value={qty} onChange={(e) => setQty(+e.target.value)} />
          <div className="flex items-end">
            <Button variant="secondary" className="w-full" onClick={addLine} disabled={!productId || qty <= 0}>
              <Plus size={16} /> إضافة للسلة
            </Button>
          </div>
          <div className="flex items-end">
            <Button className="w-full" onClick={create} loading={loading} disabled={!repId || cart.length === 0}>
              {loading ? 'جاري إنشاء الإذن...' : 'إنشاء الإذن'}
            </Button>
          </div>
        </div>

        {cart.length > 0 && (
          <div className="mt-4">
            <Table>
              <thead>
                <tr><Th>المنتج</Th><Th>الكمية</Th><Th>سعر البيع</Th><Th>الإجمالي</Th><Th>{' '}</Th></tr>
              </thead>
              <tbody>
                {cart.map((c) => (
                  <tr key={c.productId}>
                    <Td className="font-medium">{c.productName}</Td>
                    <Td>{c.quantity}</Td>
                    <Td>{formatMoney(c.unitPrice)}</Td>
                    <Td className="font-bold">{formatMoney(c.quantity * c.unitPrice)}</Td>
                    <Td>
                      <button className="text-slate-400 hover:text-red-600" onClick={() => setCart(cart.filter((x) => x.productId !== c.productId))}>
                        <Trash2 size={16} />
                      </button>
                    </Td>
                  </tr>
                ))}
              </tbody>
            </Table>
          </div>
        )}
        {err && <p className="mt-3 text-sm text-red-600">{err}</p>}
      </Card>

      <Card>
        <div className="mb-4 flex flex-wrap items-end justify-between gap-3">
          <CardTitle subtitle="اضغط على أي إذن لعرض الأصناف والكميات">ما طلع مع كل مندوب</CardTitle>
          <Select label="تصفية بالمندوب" value={filterRepId} onChange={(e) => setFilterRepId(e.target.value)} className="min-w-[200px]">
            <option value="">كل المندوبين</option>
            {reps.map((r) => <option key={r.id} value={r.id}>{r.name}</option>)}
          </Select>
        </div>

        <div className="mb-6 grid gap-3 md:grid-cols-2 xl:grid-cols-3">
          {byRep.map(([id, info]) => (
            <div key={id} className="rounded-2xl border border-slate-100 bg-slate-50/80 p-4">
              <p className="font-bold text-slate-900">{info.name}</p>
              <p className="mt-1 text-sm text-slate-500">{info.deliveries.length} إذن تسليم</p>
              <p className="mt-2 text-sm">إجمالي كميات: <b>{info.totalQty}</b></p>
              <p className="text-sm">إجمالي قيمة: <b className="text-brand-700">{formatMoney(info.totalValue)}</b></p>
            </div>
          ))}
          {byRep.length === 0 && <p className="text-slate-400">لا توجد تسليمات بعد</p>}
        </div>

        <Table>
          <thead>
                <tr>
              <Th>{' '}</Th>
              <Th>رقم الإذن</Th>
              <Th>المندوب</Th>
              <Th>التاريخ</Th>
              <Th>الأصناف</Th>
              <Th>القيمة</Th>
              <Th>الحالة</Th>
            </tr>
          </thead>
          <tbody>
            {deliveries.map((d) => {
              const open = expandedId === d.id
              return (
                <Fragment key={d.id}>
                  <tr
                    className="cursor-pointer hover:bg-slate-50"
                    onClick={() => setExpandedId(open ? null : d.id)}
                  >
                    <Td>{open ? <ChevronUp size={16} /> : <ChevronDown size={16} />}</Td>
                    <Td className="font-mono text-xs">{d.deliveryNumber}</Td>
                    <Td className="font-medium">{d.representativeName}</Td>
                    <Td>{formatDate(d.deliveryDate)}</Td>
                    <Td>{d.items.length}</Td>
                    <Td className="font-bold">{formatMoney(d.totalValue)}</Td>
                    <Td>
                      <Badge variant={d.status === 'Settled' ? 'success' : 'warning'}>{d.status}</Badge>
                    </Td>
                  </tr>
                  {open && (
                    <tr>
                      <Td colSpan={7} className="bg-slate-50/80">
                        <div className="p-2">
                          <p className="mb-2 text-sm font-semibold text-slate-700">تفاصيل ما طلع مع {d.representativeName}</p>
                          <Table>
                            <thead>
                              <tr><Th>المنتج</Th><Th>الكمية</Th><Th>سعر الوحدة</Th><Th>الإجمالي</Th></tr>
                            </thead>
                            <tbody>
                              {d.items.map((item) => (
                                <tr key={`${d.id}-${item.productId}`}>
                                  <Td className="font-medium">{item.productName}</Td>
                                  <Td>{item.quantity}</Td>
                                  <Td>{formatMoney(item.unitPrice)}</Td>
                                  <Td className="font-bold">{formatMoney(item.totalPrice)}</Td>
                                </tr>
                              ))}
                            </tbody>
                          </Table>
                        </div>
                      </Td>
                    </tr>
                  )}
                </Fragment>
              )
            })}
          </tbody>
        </Table>
      </Card>
    </div>
  )
}
