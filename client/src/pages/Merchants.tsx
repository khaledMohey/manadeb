import { useEffect, useState } from 'react'
import { getData, postData, putData } from '../lib/api'
import { useToast } from '../components/ui/Toast'
import type { Customer, StatementLine } from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Input, Select } from '../components/ui/Input'
import { Table, Th, Td } from '../components/ui/Table'
import { formatMoney } from '../lib/utils'

export function Merchants() {
  const toast = useToast()
  const [items, setItems] = useState<Customer[]>([])
  const [selected, setSelected] = useState<Customer | null>(null)
  const [form, setForm] = useState({ name: '', phone: '', address: '', creditLimit: 0, isActive: true, notes: '' })
  const [payment, setPayment] = useState(0)
  const [paymentMethod, setPaymentMethod] = useState('1')
  const [statement, setStatement] = useState<StatementLine[]>([])
  const [saving, setSaving] = useState(false)
  const [paying, setPaying] = useState(false)

  const load = () => getData<Customer[]>('/customers').then(setItems)
  useEffect(() => { load() }, [])

  const save = async () => {
    if (saving) return
    setSaving(true)
    try {
      if (selected) {
        await putData(`/customers/${selected.id}`, {
          ...form,
          id: selected.id,
          balance: selected.balance,
        })
        toast.success('تم تعديل التاجر')
      } else {
        await postData('/customers', { ...form, balance: 0 })
        toast.success('تم حفظ التاجر')
      }
      setForm({ name: '', phone: '', address: '', creditLimit: 0, isActive: true, notes: '' })
      setSelected(null)
      await load()
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'حدث خطأ')
    } finally {
      setSaving(false)
    }
  }

  const addPayment = async () => {
    if (!selected || payment <= 0 || paying) return
    setPaying(true)
    try {
      await postData('/customers/payments', {
        customerId: selected.id,
        amount: payment,
        method: +paymentMethod,
        isDirectToWarehouse: false,
      })
      setPayment(0)
      toast.success('تم تسجيل الدفعة')
      await load()
      const refreshed = await getData<Customer[]>('/customers')
      setSelected(refreshed.find((c) => c.id === selected.id) ?? null)
    } catch (e: unknown) {
      toast.error(e instanceof Error ? e.message : 'حدث خطأ')
    } finally {
      setPaying(false)
    }
  }

  const loadStatement = async () => {
    if (!selected) return
    setStatement(await getData<StatementLine[]>(`/customers/${selected.id}/statement`))
  }

  return (
    <div className="space-y-6">
      <div className="grid gap-6 xl:grid-cols-3">
        <Card className="xl:col-span-2">
          <CardTitle subtitle={`${items.length} تاجر`}>قائمة التجار</CardTitle>
          <Table>
            <thead>
              <tr><Th>الاسم</Th><Th>الهاتف</Th><Th>العنوان</Th><Th>الرصيد</Th><Th>{' '}</Th></tr>
            </thead>
            <tbody>
              {items.map((c) => (
                <tr
                  key={c.id}
                  onClick={() => {
                    setSelected(c)
                    setForm({
                      name: c.name,
                      phone: c.phone ?? '',
                      address: c.address ?? '',
                      creditLimit: c.creditLimit,
                      isActive: c.isActive,
                      notes: c.notes ?? '',
                    })
                  }}
                  className={`cursor-pointer hover:bg-slate-50 ${selected?.id === c.id ? 'bg-brand-50/70' : ''}`}
                >
                  <Td className="font-medium">{c.name}</Td>
                  <Td>{c.phone ?? '—'}</Td>
                  <Td>{c.address ?? '—'}</Td>
                  <Td className={c.balance > 0 ? 'text-red-600 font-semibold' : ''}>{formatMoney(c.balance)}</Td>
                  <Td>
                    <Button variant="ghost" onClick={(e) => { e.stopPropagation(); setSelected(c); setForm({ name: c.name, phone: c.phone ?? '', address: c.address ?? '', creditLimit: c.creditLimit, isActive: c.isActive, notes: c.notes ?? '' }) }}>
                      تعديل
                    </Button>
                  </Td>
                </tr>
              ))}
            </tbody>
          </Table>
        </Card>

        <div className="space-y-6">
          <Card>
            <CardTitle>{selected ? 'تعديل تاجر' : 'تاجر جديد'}</CardTitle>
            <div className="space-y-3">
              <Input label="الاسم" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
              <Input label="الهاتف" value={form.phone} onChange={(e) => setForm({ ...form, phone: e.target.value })} />
              <Input label="العنوان" value={form.address} onChange={(e) => setForm({ ...form, address: e.target.value })} />
              <Input label="حد الائتمان" type="number" value={form.creditLimit} onChange={(e) => setForm({ ...form, creditLimit: +e.target.value })} />
              <Input label="ملاحظات" value={form.notes} onChange={(e) => setForm({ ...form, notes: e.target.value })} />
              <div className="flex gap-2">
                <Button onClick={save} loading={saving}>
                  {saving ? 'جاري الحفظ...' : 'حفظ'}
                </Button>
                {selected && (
                  <Button variant="ghost" onClick={() => {
                    setSelected(null)
                    setForm({ name: '', phone: '', address: '', creditLimit: 0, isActive: true, notes: '' })
                    setStatement([])
                  }}>
                    جديد
                  </Button>
                )}
              </div>
            </div>
          </Card>

          {selected && (
            <Card>
              <CardTitle>دفعة — {selected.name}</CardTitle>
              <div className="space-y-3">
                <Input type="number" label="المبلغ" value={payment || ''} onChange={(e) => setPayment(+e.target.value)} />
                <Select label="طريقة الدفع" value={paymentMethod} onChange={(e) => setPaymentMethod(e.target.value)}>
                  <option value="1">كاش</option>
                  <option value="2">انستا باي</option>
                </Select>
                <Button onClick={addPayment} loading={paying}>
                  {paying ? 'جاري التسجيل...' : 'تسجيل دفعة'}
                </Button>
                <Button variant="secondary" onClick={loadStatement}>عرض كشف الحساب</Button>
              </div>
            </Card>
          )}
        </div>
      </div>

      {statement.length > 0 && (
        <Card>
          <CardTitle>كشف حساب — {selected?.name}</CardTitle>
          <Table>
            <thead>
              <tr><Th>تاريخ</Th><Th>نوع</Th><Th>مرجع</Th><Th>مدين</Th><Th>دائن</Th><Th>رصيد</Th></tr>
            </thead>
            <tbody>
              {statement.map((l, i) => (
                <tr key={i}>
                  <Td>{new Date(l.date).toLocaleDateString('ar')}</Td>
                  <Td>{l.type}</Td>
                  <Td>{l.reference}</Td>
                  <Td>{formatMoney(l.debit)}</Td>
                  <Td>{formatMoney(l.credit)}</Td>
                  <Td className="font-semibold">{formatMoney(l.balance)}</Td>
                </tr>
              ))}
            </tbody>
          </Table>
        </Card>
      )}
    </div>
  )
}
