import { useEffect, useState } from 'react'
import { getData, postData, putData } from '../lib/api'
import { useAction } from '../lib/useAction'
import type { Representative } from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Input } from '../components/ui/Input'
import { Table, Th, Td } from '../components/ui/Table'
import { Badge } from '../components/ui/Badge'
import { formatMoney } from '../lib/utils'

export function Representatives() {
  const { loading, run } = useAction()
  const [items, setItems] = useState<Representative[]>([])
  const [form, setForm] = useState({
    name: '',
    phone: '',
    hourlyRate: 0,
    isActive: true,
    username: '',
    password: '',
  })
  const [editId, setEditId] = useState<number | null>(null)

  const load = () => getData<Representative[]>('/representatives').then(setItems)
  useEffect(() => { load() }, [])

  const save = () => run(async () => {
    const payload = {
      ...form,
      id: editId ?? 0,
      password: form.password || undefined,
      username: form.username || undefined,
    }
    if (editId) await putData(`/representatives/${editId}`, payload)
    else await postData('/representatives', payload)
    setForm({ name: '', phone: '', hourlyRate: 0, isActive: true, username: '', password: '' })
    setEditId(null)
    await load()
  }, editId ? 'تم تعديل المندوب' : 'تم إضافة المندوب')

  return (
    <div>
      <div className="grid gap-6 lg:grid-cols-3">
        <Card className="lg:col-span-2">
          <Table>
            <thead>
              <tr><Th>الاسم</Th><Th>الهاتف</Th><Th>سعر الساعة</Th><Th>حساب الدخول</Th><Th>إجراءات</Th></tr>
            </thead>
            <tbody>
              {items.map((r) => (
                <tr key={r.id}>
                  <Td className="font-medium">{r.name}</Td>
                  <Td>{r.phone ?? '—'}</Td>
                  <Td>{formatMoney(r.hourlyRate)}</Td>
                  <Td>
                    {r.hasLogin
                      ? <Badge variant="success">{r.username}</Badge>
                      : <Badge variant="warning">بدون حساب</Badge>}
                  </Td>
                  <Td>
                    <Button
                      variant="ghost"
                      onClick={() => {
                        setEditId(r.id)
                        setForm({
                          name: r.name,
                          phone: r.phone ?? '',
                          hourlyRate: r.hourlyRate,
                          isActive: r.isActive,
                          username: r.username ?? '',
                          password: '',
                        })
                      }}
                    >
                      تعديل
                    </Button>
                  </Td>
                </tr>
              ))}
            </tbody>
          </Table>
        </Card>
        <Card>
          <CardTitle>{editId ? 'تعديل مندوب' : 'مندوب جديد'}</CardTitle>
          <div className="space-y-3">
            <Input label="الاسم" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
            <Input label="الهاتف" value={form.phone} onChange={(e) => setForm({ ...form, phone: e.target.value })} />
            <Input label="سعر الساعة" type="number" value={form.hourlyRate} onChange={(e) => setForm({ ...form, hourlyRate: +e.target.value })} />
            <Input label="اسم المستخدم (للدخول)" value={form.username} onChange={(e) => setForm({ ...form, username: e.target.value })} />
            <Input label="كلمة المرور" type="password" value={form.password} onChange={(e) => setForm({ ...form, password: e.target.value })} placeholder={editId ? 'اتركها فارغة إن لم تتغير' : ''} />
            <Button onClick={save} loading={loading}>
              {loading ? 'جاري الحفظ...' : 'حفظ'}
            </Button>
          </div>
        </Card>
      </div>
    </div>
  )
}
