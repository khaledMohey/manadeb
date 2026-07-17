import { useEffect, useState } from 'react'
import { PackagePlus, Pencil, Plus, Search, Trash2 } from 'lucide-react'
import { deleteReq, getData, postData, putData } from '../lib/api'
import { useToast } from '../components/ui/Toast'
import type { RawMaterial, RawMaterialForm } from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Input } from '../components/ui/Input'
import { Table, Th, Td } from '../components/ui/Table'

const empty: RawMaterialForm = { name: '', code: '', currentQuantity: 0, unit: 'قطعة', notes: '' }

export function RawMaterials() {
  const toast = useToast()
  const [items, setItems] = useState<RawMaterial[]>([])
  const [search, setSearch] = useState('')
  const [form, setForm] = useState<RawMaterialForm>(empty)
  const [editId, setEditId] = useState<number | null>(null)
  const [qtyMaterialId, setQtyMaterialId] = useState<number | null>(null)
  const [addQty, setAddQty] = useState(0)
  const [saving, setSaving] = useState(false)
  const [addingQty, setAddingQty] = useState(false)

  const load = () =>
    getData<RawMaterial[]>('/rawmaterials', { search: search || undefined })
      .then(setItems)
      .catch((e) => toast.error(e.message))

  useEffect(() => { load() }, [search])

  const save = async () => {
    if (saving) return
    setSaving(true)
    try {
      if (editId) {
        await putData(`/rawmaterials/${editId}`, {
          name: form.name,
          code: form.code,
          unit: form.unit,
          notes: form.notes,
          currentQuantity: 0,
        })
        toast.success('تم تعديل الخامة')
      } else {
        await postData('/rawmaterials', form)
        toast.success('تم حفظ الخامة')
      }
      setForm(empty)
      setEditId(null)
      load()
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'حدث خطأ')
    } finally {
      setSaving(false)
    }
  }

  const remove = async (id: number) => {
    if (!confirm('حذف الخامة؟')) return
    try {
      await deleteReq(`/rawmaterials/${id}`)
      toast.success('تم حذف الخامة')
      load()
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'حدث خطأ')
    }
  }

  const addQuantity = async () => {
    if (!qtyMaterialId || addQty <= 0 || addingQty) return
    setAddingQty(true)
    try {
      await postData(`/rawmaterials/${qtyMaterialId}/add-quantity`, {
        quantity: addQty,
        reference: 'إضافة للمخزن',
      })
      toast.success('تم إضافة الكمية')
      setAddQty(0)
      setQtyMaterialId(null)
      load()
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'حدث خطأ')
    } finally {
      setAddingQty(false)
    }
  }

  return (
    <div className="space-y-6">
      <div className="grid gap-6 lg:grid-cols-3">
        <div className="lg:col-span-2 space-y-6">
          <Card>
            <div className="mb-4 flex gap-2">
              <div className="relative flex-1">
                <Search className="absolute right-3 top-1/2 -translate-y-1/2 text-slate-400" size={18} />
                <input
                  className="w-full rounded-xl border border-slate-200 py-2.5 pr-10 pl-4 text-sm"
                  placeholder="بحث في الخامات..."
                  value={search}
                  onChange={(e) => setSearch(e.target.value)}
                />
              </div>
              <Button variant="secondary" onClick={load}>تحديث</Button>
            </div>
            <Table>
              <thead>
                <tr>
                  <Th>كود</Th>
                  <Th>الاسم</Th>
                  <Th>الكمية</Th>
                  <Th>الوحدة</Th>
                  <Th>إجراءات</Th>
                </tr>
              </thead>
              <tbody>
                {items.length === 0 ? (
                  <tr><Td colSpan={5} className="py-8 text-center text-slate-400">لا توجد خامات بعد</Td></tr>
                ) : items.map((m) => (
                  <tr key={m.id} className="hover:bg-slate-50">
                    <Td className="font-mono text-xs">{m.code}</Td>
                    <Td className="font-medium">{m.name}</Td>
                    <Td className="font-bold text-brand-700">{m.currentQuantity}</Td>
                    <Td>{m.unit}</Td>
                    <Td>
                      <button
                        className="p-1 text-slate-400 hover:text-emerald-600"
                        title="إضافة كمية"
                        onClick={() => { setQtyMaterialId(m.id); setAddQty(0) }}
                      >
                        <PackagePlus size={16} />
                      </button>
                      <button
                        className="p-1 text-slate-400 hover:text-brand-600"
                        onClick={() => {
                          setEditId(m.id)
                          setForm({ name: m.name, code: m.code, currentQuantity: m.currentQuantity, unit: m.unit, notes: m.notes ?? '' })
                        }}
                      >
                        <Pencil size={16} />
                      </button>
                      <button className="p-1 text-slate-400 hover:text-red-600" onClick={() => remove(m.id)}>
                        <Trash2 size={16} />
                      </button>
                    </Td>
                  </tr>
                ))}
              </tbody>
            </Table>
          </Card>

          {qtyMaterialId && (
            <Card>
              <CardTitle subtitle={items.find((x) => x.id === qtyMaterialId)?.name}>إضافة كمية للخامة</CardTitle>
              <div className="flex flex-wrap items-end gap-3">
                <Input label="الكمية" type="number" value={addQty || ''} onChange={(e) => setAddQty(+e.target.value)} />
                <Button onClick={addQuantity} loading={addingQty}>
                  <Plus size={16} /> {addingQty ? 'جاري الإضافة...' : 'إضافة'}
                </Button>
                <Button variant="ghost" onClick={() => setQtyMaterialId(null)}>إلغاء</Button>
              </div>
            </Card>
          )}
        </div>

        <Card>
          <CardTitle>{editId ? 'تعديل خامة' : 'خامة جديدة'}</CardTitle>
          <div className="space-y-3">
            <Input label="الاسم" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
            <Input label="الكود" value={form.code} onChange={(e) => setForm({ ...form, code: e.target.value })} />
            <Input label="الوحدة" value={form.unit} onChange={(e) => setForm({ ...form, unit: e.target.value })} />
            {!editId && (
              <Input
                label="كمية افتتاحية"
                type="number"
                value={form.currentQuantity}
                onChange={(e) => setForm({ ...form, currentQuantity: +e.target.value })}
              />
            )}
            <Input label="ملاحظات" value={form.notes ?? ''} onChange={(e) => setForm({ ...form, notes: e.target.value })} />
            <div className="flex gap-2 pt-2">
              <Button onClick={save} loading={saving}>
                <Plus size={16} /> {saving ? 'جاري الحفظ...' : 'حفظ'}
              </Button>
              {editId && <Button variant="ghost" onClick={() => { setEditId(null); setForm(empty) }}>إلغاء</Button>}
            </div>
          </div>
        </Card>
      </div>
    </div>
  )
}
