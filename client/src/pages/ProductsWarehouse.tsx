import { useEffect, useMemo, useState } from 'react'
import { Banknote, Layers, Pencil, Plus, Search, ShoppingCart, Trash2, Wallet } from 'lucide-react'
import { deleteReq, getData, postData, putData } from '../lib/api'
import { useToast } from '../components/ui/Toast'
import type { Product, ProductBatch, ProductBatchCreate, ProductForm, RawMaterial } from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Input, Select } from '../components/ui/Input'
import { Table, Th, Td } from '../components/ui/Table'
import { Badge } from '../components/ui/Badge'
import { formatDate, formatMoney } from '../lib/utils'
import { StatCard } from '../components/ui/StatCard'

const emptyProduct: ProductForm = {
  name: '',
  code: '',
  currentQuantity: 0,
  salePrice: 0,
  purchasePrice: 0,
  unit: 'قطعة',
  minimumStock: 5,
}

type MaterialLine = { rawMaterialId: string; quantity: number }

export function ProductsWarehouse() {
  const toast = useToast()
  const [items, setItems] = useState<Product[]>([])
  const [rawMaterials, setRawMaterials] = useState<RawMaterial[]>([])
  const [search, setSearch] = useState('')
  const [form, setForm] = useState<ProductForm>(emptyProduct)
  const [editId, setEditId] = useState<number | null>(null)
  const [selectedProductId, setSelectedProductId] = useState<number | null>(null)
  const [batches, setBatches] = useState<ProductBatch[]>([])
  const [savingProduct, setSavingProduct] = useState(false)
  const [savingBatch, setSavingBatch] = useState(false)

  const [batchQty, setBatchQty] = useState(0)
  const [batchCost, setBatchCost] = useState(0)
  const [batchSale, setBatchSale] = useState(0)
  const [batchNotes, setBatchNotes] = useState('')
  const [consumeRaw, setConsumeRaw] = useState(false)
  const [materialLines, setMaterialLines] = useState<MaterialLine[]>([{ rawMaterialId: '', quantity: 0 }])

  const loadProducts = () =>
    getData<Product[]>('/products', { search: search || undefined })
      .then(setItems)
      .catch((e) => toast.error(e.message))

  const loadBatches = (productId: number) =>
    getData<ProductBatch[]>(`/products/${productId}/batches`)
      .then(setBatches)
      .catch((e) => toast.error(e.message))

  useEffect(() => {
    loadProducts()
    getData<RawMaterial[]>('/rawmaterials').then(setRawMaterials).catch(() => undefined)
  }, [search])

  useEffect(() => {
    if (selectedProductId) loadBatches(selectedProductId)
    else setBatches([])
  }, [selectedProductId])

  const totals = useMemo(() => items.reduce(
    (acc, p) => {
      const saleValue = p.inventorySaleValue ?? 0
      const purchaseValue = p.inventoryCostValue ?? 0
      return {
        sale: acc.sale + saleValue,
        purchase: acc.purchase + purchaseValue,
        profit: acc.profit + (saleValue - purchaseValue),
      }
    },
    { sale: 0, purchase: 0, profit: 0 }
  ), [items])

  const selectedProduct = items.find((p) => p.id === selectedProductId) ?? null

  const saveProduct = async () => {
    if (savingProduct) return
    setSavingProduct(true)
    try {
      const payload = { ...form, currentQuantity: 0 }
      if (editId) await putData(`/products/${editId}`, payload)
      else await postData('/products', payload)
      toast.success(editId ? 'تم تعديل المنتج' : 'تم حفظ المنتج')
      setForm(emptyProduct)
      setEditId(null)
      loadProducts()
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'حدث خطأ')
    } finally {
      setSavingProduct(false)
    }
  }

  const removeProduct = async (id: number) => {
    if (!confirm('حذف المنتج؟')) return
    try {
      await deleteReq(`/products/${id}`)
      toast.success('تم حذف المنتج')
      if (selectedProductId === id) setSelectedProductId(null)
      loadProducts()
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'حدث خطأ')
    }
  }

  const addMaterialLine = () => setMaterialLines([...materialLines, { rawMaterialId: '', quantity: 0 }])

  const saveBatch = async () => {
    if (!selectedProductId || savingBatch) return
    setSavingBatch(true)
    try {
      const payload: ProductBatchCreate = {
        quantity: batchQty,
        unitCost: batchCost,
        salePrice: batchSale,
        notes: batchNotes || undefined,
        consumeRawMaterials: consumeRaw,
        materials: consumeRaw
          ? materialLines
            .filter((l) => l.rawMaterialId && l.quantity > 0)
            .map((l) => ({ rawMaterialId: +l.rawMaterialId, quantity: l.quantity }))
          : [],
      }
      await postData(`/products/${selectedProductId}/batches`, payload)
      toast.success('تم إضافة الدفعة وخصم الخامات إن وجدت')
      setBatchQty(0)
      setBatchCost(0)
      setBatchSale(0)
      setBatchNotes('')
      setConsumeRaw(false)
      setMaterialLines([{ rawMaterialId: '', quantity: 0 }])
      loadProducts()
      loadBatches(selectedProductId)
      getData<RawMaterial[]>('/rawmaterials').then(setRawMaterials)
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'حدث خطأ')
    } finally {
      setSavingBatch(false)
    }
  }

  return (
    <div className="space-y-6">
      <div className="grid gap-4 md:grid-cols-3">
        <StatCard title="توتال سعر البيع" value={totals.sale} icon={ShoppingCart} accent="indigo" />
        <StatCard title="توتال سعر التكلفة" value={totals.purchase} icon={Wallet} accent="amber" />
        <StatCard title="توتال الربح" value={totals.profit} icon={Banknote} accent={totals.profit >= 0 ? 'emerald' : 'rose'} />
      </div>

      <div className="grid gap-6 xl:grid-cols-3">
        <div className="xl:col-span-2 space-y-6">
          <Card>
            <div className="mb-4 flex gap-2">
              <div className="relative flex-1">
                <Search className="absolute right-3 top-1/2 -translate-y-1/2 text-slate-400" size={18} />
                <input
                  className="w-full rounded-xl border border-slate-200 py-2.5 pr-10 pl-4 text-sm"
                  placeholder="بحث في المنتجات..."
                  value={search}
                  onChange={(e) => setSearch(e.target.value)}
                />
              </div>
              <Button variant="secondary" onClick={loadProducts}>تحديث</Button>
            </div>
            <Table>
              <thead>
                <tr>
                  <Th>كود</Th>
                  <Th>الاسم</Th>
                  <Th>كمية</Th>
                  <Th>قيمة البيع</Th>
                  <Th>قيمة التكلفة</Th>
                  <Th>الربح</Th>
                  <Th>إجراءات</Th>
                </tr>
              </thead>
              <tbody>
                {items.map((p) => (
                  <tr
                    key={p.id}
                    className={`cursor-pointer hover:bg-slate-50 ${selectedProductId === p.id ? 'bg-brand-50/70' : ''}`}
                    onClick={() => setSelectedProductId(p.id)}
                  >
                    <Td className="font-mono text-xs">{p.code}</Td>
                    <Td className="font-medium">
                      {p.name} {p.isLowStock && <Badge variant="warning">ناقص</Badge>}
                    </Td>
                    <Td>{p.currentQuantity} {p.unit}</Td>
                    <Td>{formatMoney(p.inventorySaleValue ?? 0)}</Td>
                    <Td>{formatMoney(p.inventoryCostValue ?? 0)}</Td>
                    <Td className={(p.inventorySaleValue ?? 0) - (p.inventoryCostValue ?? 0) >= 0 ? 'font-bold text-emerald-700' : 'font-bold text-rose-600'}>
                      {formatMoney((p.inventorySaleValue ?? 0) - (p.inventoryCostValue ?? 0))}
                    </Td>
                    <Td>
                      <button
                        className="p-1 text-slate-400 hover:text-brand-600"
                        onClick={(e) => {
                          e.stopPropagation()
                          setEditId(p.id)
                          setForm({
                            name: p.name,
                            code: p.code,
                            currentQuantity: 0,
                            salePrice: p.salePrice,
                            purchasePrice: p.purchasePrice,
                            unit: p.unit,
                            minimumStock: p.minimumStock,
                            notes: p.notes,
                          })
                        }}
                      >
                        <Pencil size={16} />
                      </button>
                      <button
                        className="p-1 text-slate-400 hover:text-red-600"
                        onClick={(e) => { e.stopPropagation(); removeProduct(p.id) }}
                      >
                        <Trash2 size={16} />
                      </button>
                    </Td>
                  </tr>
                ))}
              </tbody>
            </Table>
          </Card>

          {selectedProduct && (
            <Card>
              <CardTitle
                subtitle={`الرصيد الحالي: ${selectedProduct.currentQuantity} ${selectedProduct.unit}`}
                action={<Badge variant="default"><Layers size={12} className="ml-1" /> دفعات</Badge>}
              >
                دفعات المنتج: {selectedProduct.name}
              </CardTitle>

              <div className="mb-5 grid gap-3 rounded-2xl border border-slate-100 bg-slate-50/70 p-4 md:grid-cols-2">
                <Input label="كمية الدفعة" type="number" value={batchQty || ''} onChange={(e) => setBatchQty(+e.target.value)} />
                <Input label="سعر تكلفة الواحدة" type="number" value={batchCost || ''} onChange={(e) => setBatchCost(+e.target.value)} />
                <Input label="سعر بيع الواحدة" type="number" value={batchSale || ''} onChange={(e) => setBatchSale(+e.target.value)} />
                <Input label="ملاحظات" value={batchNotes} onChange={(e) => setBatchNotes(e.target.value)} />

                <label className="flex items-center gap-2 md:col-span-2 text-sm font-semibold text-slate-700">
                  <input type="checkbox" checked={consumeRaw} onChange={(e) => setConsumeRaw(e.target.checked)} />
                  سحب خامات من مخزن الخامات لهذه الدفعة
                </label>

                {consumeRaw && (
                  <div className="md:col-span-2 space-y-3">
                    {materialLines.map((line, idx) => (
                      <div key={idx} className="grid gap-3 md:grid-cols-[1fr_140px_auto]">
                        <Select
                          label={idx === 0 ? 'الخامة' : undefined}
                          value={line.rawMaterialId}
                          onChange={(e) => {
                            const next = [...materialLines]
                            next[idx] = { ...next[idx], rawMaterialId: e.target.value }
                            setMaterialLines(next)
                          }}
                        >
                          <option value="">اختر خامة</option>
                          {rawMaterials.map((m) => (
                            <option key={m.id} value={m.id}>
                              {m.name} (متاح: {m.currentQuantity} {m.unit})
                            </option>
                          ))}
                        </Select>
                        <Input
                          label={idx === 0 ? 'الكمية المسحوبة' : undefined}
                          type="number"
                          value={line.quantity || ''}
                          onChange={(e) => {
                            const next = [...materialLines]
                            next[idx] = { ...next[idx], quantity: +e.target.value }
                            setMaterialLines(next)
                          }}
                        />
                        <div className={idx === 0 ? 'pt-7' : ''}>
                          <Button
                            variant="ghost"
                            onClick={() => setMaterialLines(materialLines.filter((_, i) => i !== idx))}
                            disabled={materialLines.length === 1}
                          >
                            حذف
                          </Button>
                        </div>
                      </div>
                    ))}
                    <Button variant="secondary" onClick={addMaterialLine}>إضافة خامة أخرى</Button>
                  </div>
                )}

                <div className="md:col-span-2">
                  <Button onClick={saveBatch} loading={savingBatch} disabled={batchQty <= 0}>
                    <Plus size={16} /> {savingBatch ? 'جاري الإضافة...' : 'إضافة دفعة للمخزن'}
                  </Button>
                </div>
              </div>

              <Table>
                <thead>
                  <tr>
                    <Th>رقم الدفعة</Th>
                    <Th>التاريخ</Th>
                    <Th>الكمية</Th>
                    <Th>المتبقي</Th>
                    <Th>تكلفة</Th>
                    <Th>بيع</Th>
                    <Th>خامات مستهلكة</Th>
                  </tr>
                </thead>
                <tbody>
                  {batches.length === 0 ? (
                    <tr><Td colSpan={7} className="py-8 text-center text-slate-400">لا توجد دفعات بعد — أضف أول دفعة</Td></tr>
                  ) : batches.map((b) => (
                    <tr key={b.id}>
                      <Td className="font-mono text-xs">{b.batchNumber}</Td>
                      <Td>{formatDate(b.productionDate)}</Td>
                      <Td>{b.quantity}</Td>
                      <Td className="font-bold">{b.remainingQuantity}</Td>
                      <Td>{formatMoney(b.unitCost)}</Td>
                      <Td>{formatMoney(b.salePrice)}</Td>
                      <Td className="text-xs text-slate-600">
                        {b.materials.length === 0
                          ? '—'
                          : b.materials.map((m) => `${m.rawMaterialName}: ${m.quantity} ${m.rawMaterialUnit}`).join(' | ')}
                      </Td>
                    </tr>
                  ))}
                </tbody>
              </Table>
            </Card>
          )}
        </div>

        <Card>
          <CardTitle>{editId ? 'تعديل منتج' : 'تعريف منتج جديد'}</CardTitle>
          <p className="mb-3 text-xs text-slate-500">الكمية تُضاف عبر الدفعات وليس من التعريف مباشرة.</p>
          <div className="space-y-3">
            <Input label="الاسم" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
            <Input label="الكود" value={form.code} onChange={(e) => setForm({ ...form, code: e.target.value })} />
            <Input label="الوحدة" value={form.unit} onChange={(e) => setForm({ ...form, unit: e.target.value })} />
            <Input label="سعر بيع افتراضي" type="number" value={form.salePrice} onChange={(e) => setForm({ ...form, salePrice: +e.target.value })} />
            <Input label="سعر تكلفة افتراضي" type="number" value={form.purchasePrice} onChange={(e) => setForm({ ...form, purchasePrice: +e.target.value })} />
            <Input label="حد التنبيه" type="number" value={form.minimumStock} onChange={(e) => setForm({ ...form, minimumStock: +e.target.value })} />
            <div className="flex gap-2 pt-2">
              <Button onClick={saveProduct} loading={savingProduct}>
                <Plus size={16} /> {savingProduct ? 'جاري الحفظ...' : 'حفظ'}
              </Button>
              {editId && <Button variant="ghost" onClick={() => { setEditId(null); setForm(emptyProduct) }}>إلغاء</Button>}
            </div>
          </div>
        </Card>
      </div>
    </div>
  )
}
