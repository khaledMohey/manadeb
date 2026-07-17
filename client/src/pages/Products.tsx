import { useEffect, useMemo, useState } from 'react'
import { Banknote, Pencil, Plus, Search, ShoppingCart, Trash2, Wallet } from 'lucide-react'
import { deleteReq, getData, postData, putData } from '../lib/api'
import type { Product, ProductForm } from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Input } from '../components/ui/Input'
import { Table, Th, Td } from '../components/ui/Table'
import { Badge } from '../components/ui/Badge'
import { formatMoney } from '../lib/utils'
import { StatCard } from '../components/ui/StatCard'

const empty: ProductForm = { name: '', code: '', currentQuantity: 0, salePrice: 0, purchasePrice: 0, unit: 'قطعة', minimumStock: 5 }

export function Products() {
  const [items, setItems] = useState<Product[]>([])
  const [search, setSearch] = useState('')
  const [form, setForm] = useState<ProductForm>(empty)
  const [editId, setEditId] = useState<number | null>(null)
  const [msg, setMsg] = useState('')
  const [err, setErr] = useState('')

  const load = () => getData<Product[]>('/products', { search: search || undefined }).then(setItems).catch((e) => setErr(e.message))

  useEffect(() => { load() }, [search])

  const totals = useMemo(() => items.reduce(
    (acc, p) => {
      const saleValue = p.salePrice * p.currentQuantity
      const purchaseValue = p.purchasePrice * p.currentQuantity
      return {
        sale: acc.sale + saleValue,
        purchase: acc.purchase + purchaseValue,
        profit: acc.profit + (saleValue - purchaseValue),
      }
    },
    { sale: 0, purchase: 0, profit: 0 }
  ), [items])

  const save = async () => {
    try {
      if (editId) await putData(`/products/${editId}`, form)
      else await postData('/products', form)
      setMsg('تم الحفظ'); setForm(empty); setEditId(null); load()
    } catch (e: unknown) { setErr(e instanceof Error ? e.message : 'خطأ') }
  }

  const remove = async (id: number) => {
    if (!confirm('حذف المنتج؟')) return
    await deleteReq(`/products/${id}`); load()
  }

  return (
    <div className="space-y-6">
      <div className="grid gap-4 md:grid-cols-3">
        <StatCard title="توتال سعر البيع" value={totals.sale} icon={ShoppingCart} accent="indigo" />
        <StatCard title="توتال سعر الشراء" value={totals.purchase} icon={Wallet} accent="amber" />
        <StatCard title="توتال الربح" value={totals.profit} icon={Banknote} accent={totals.profit >= 0 ? 'emerald' : 'rose'} />
      </div>

      <div className="grid gap-6 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <Card>
            <div className="mb-4 flex gap-2">
              <div className="relative flex-1">
                <Search className="absolute right-3 top-1/2 -translate-y-1/2 text-slate-400" size={18} />
                <input className="w-full rounded-xl border border-slate-200 py-2.5 pr-10 pl-4 text-sm" placeholder="بحث..." value={search} onChange={(e) => setSearch(e.target.value)} />
              </div>
              <Button variant="secondary" onClick={load}>تحديث</Button>
            </div>
            <Table>
              <thead><tr><Th>كود</Th><Th>الاسم</Th><Th>كمية</Th><Th>بيع</Th><Th>شراء</Th><Th>الربح</Th><Th>إجراءات</Th></tr></thead>
              <tbody>
                {items.map((p) => (
                  <tr key={p.id} className="hover:bg-slate-50">
                    <Td>{p.code}</Td>
                    <Td className="font-medium">{p.name} {p.isLowStock && <Badge variant="warning">ناقص</Badge>}</Td>
                    <Td>{p.currentQuantity} {p.unit}</Td>
                    <Td>{formatMoney(p.salePrice)}</Td>
                    <Td>{formatMoney(p.purchasePrice)}</Td>
                    <Td className={(p.salePrice - p.purchasePrice) * p.currentQuantity >= 0 ? 'font-bold text-emerald-700' : 'font-bold text-rose-600'}>
                      {formatMoney((p.salePrice - p.purchasePrice) * p.currentQuantity)}
                    </Td>
                    <Td>
                      <button className="p-1 text-slate-400 hover:text-brand-600" onClick={() => { setEditId(p.id); setForm({ name: p.name, code: p.code, currentQuantity: p.currentQuantity, salePrice: p.salePrice, purchasePrice: p.purchasePrice, unit: p.unit, minimumStock: p.minimumStock }) }}><Pencil size={16} /></button>
                      <button className="p-1 text-slate-400 hover:text-red-600" onClick={() => remove(p.id)}><Trash2 size={16} /></button>
                    </Td>
                  </tr>
                ))}
              </tbody>
            </Table>
          </Card>
        </div>
        <Card>
          <CardTitle>{editId ? 'تعديل منتج' : 'منتج جديد'}</CardTitle>
          <div className="space-y-3">
            <Input label="الاسم" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
            <Input label="الكود" value={form.code} onChange={(e) => setForm({ ...form, code: e.target.value })} />
            <Input label="الوحدة" value={form.unit} onChange={(e) => setForm({ ...form, unit: e.target.value })} />
            <Input label="كمية افتتاحية" type="number" value={form.currentQuantity} onChange={(e) => setForm({ ...form, currentQuantity: +e.target.value })} disabled={!!editId} />
            <Input label="سعر البيع" type="number" value={form.salePrice} onChange={(e) => setForm({ ...form, salePrice: +e.target.value })} />
            <Input label="سعر الشراء" type="number" value={form.purchasePrice} onChange={(e) => setForm({ ...form, purchasePrice: +e.target.value })} />
            <Input label="حد التنبيه" type="number" value={form.minimumStock} onChange={(e) => setForm({ ...form, minimumStock: +e.target.value })} />
            <div className="flex gap-2 pt-2">
              <Button onClick={save}><Plus size={16} /> حفظ</Button>
              {editId && <Button variant="ghost" onClick={() => { setEditId(null); setForm(empty) }}>إلغاء</Button>}
            </div>
            {msg && <p className="text-sm text-emerald-600">{msg}</p>}
            {err && <p className="text-sm text-red-600">{err}</p>}
          </div>
        </Card>
      </div>
    </div>
  )
}
