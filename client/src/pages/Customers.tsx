import { useEffect, useState } from 'react'
import { getData, postData, putData } from '../lib/api'
import type { Customer, StatementLine } from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Input } from '../components/ui/Input'
import { Table, Th, Td } from '../components/ui/Table'
import { formatMoney } from '../lib/utils'

export function Customers() {
  const [items, setItems] = useState<Customer[]>([])
  const [selected, setSelected] = useState<Customer | null>(null)
  const [form, setForm] = useState({ name: '', phone: '', creditLimit: 0, isActive: true })
  const [payment, setPayment] = useState(0)
  const [statement, setStatement] = useState<StatementLine[]>([])

  const load = () => getData<Customer[]>('/customers').then(setItems)
  useEffect(() => { load() }, [])

  const save = async () => {
    if (selected) await putData(`/customers/${selected.id}`, { ...form, id: selected.id, balance: selected.balance })
    else await postData('/customers', { ...form, balance: 0 })
    load()
  }

  const addPayment = async () => {
    if (!selected) return
    await postData('/customers/payments', { customerId: selected.id, amount: payment, method: 1, isDirectToWarehouse: false })
    load()
  }

  const loadStatement = async () => {
    if (!selected) return
    setStatement(await getData<StatementLine[]>(`/customers/${selected.id}/statement`))
  }

  return (
    <div>      <div className="grid gap-6 xl:grid-cols-3">
        <Card className="xl:col-span-2">
          <Table>
            <thead><tr><Th>الاسم</Th><Th>الرصيد</Th><Th>إجراءات</Th></tr></thead>
            <tbody>
              {items.map((c) => (
                <tr key={c.id} onClick={() => setSelected(c)} className="cursor-pointer hover:bg-slate-50">
                  <Td className="font-medium">{c.name}</Td>
                  <Td className={c.balance > 0 ? 'text-red-600 font-semibold' : ''}>{formatMoney(c.balance)}</Td>
                  <Td><Button variant="ghost" onClick={() => setForm({ name: c.name, phone: c.phone ?? '', creditLimit: c.creditLimit, isActive: c.isActive })}>تعديل</Button></Td>
                </tr>
              ))}
            </tbody>
          </Table>
        </Card>
        <div className="space-y-6">
          <Card>
            <CardTitle>بيانات عميل</CardTitle>
            <div className="space-y-3">
              <Input label="الاسم" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
              <Input label="الهاتف" value={form.phone} onChange={(e) => setForm({ ...form, phone: e.target.value })} />
              <Button onClick={save}>حفظ</Button>
            </div>
          </Card>
          {selected && (
            <Card>
              <CardTitle>دفعة — {selected.name}</CardTitle>
              <Input type="number" value={payment} onChange={(e) => setPayment(+e.target.value)} />
              <Button className="mt-2" onClick={addPayment}>تسجيل دفعة</Button>
              <Button variant="secondary" className="mt-2 mr-2" onClick={loadStatement}>كشف حساب</Button>
            </Card>
          )}
        </div>
      </div>
      {statement.length > 0 && (
        <Card className="mt-6">
          <CardTitle>كشف الحساب</CardTitle>
          <Table>
            <thead><tr><Th>تاريخ</Th><Th>نوع</Th><Th>مدين</Th><Th>دائن</Th><Th>رصيد</Th></tr></thead>
            <tbody>
              {statement.map((l, i) => (
                <tr key={i}>
                  <Td>{new Date(l.date).toLocaleDateString('ar')}</Td>
                  <Td>{l.type}</Td>
                  <Td>{formatMoney(l.debit)}</Td>
                  <Td>{formatMoney(l.credit)}</Td>
                  <Td>{formatMoney(l.balance)}</Td>
                </tr>
              ))}
            </tbody>
          </Table>
        </Card>
      )}
    </div>
  )
}
