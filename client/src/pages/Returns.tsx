import { useEffect, useState } from 'react'
import { getData, postData } from '../lib/api'
import { useAction } from '../lib/useAction'
import type { Delivery } from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Input } from '../components/ui/Input'
import { Select } from '../components/ui/Input'
import { formatMoney } from '../lib/utils'

export function Returns() {
  const { loading, run } = useAction()
  const [open, setOpen] = useState<Delivery[]>([])
  const [selected, setSelected] = useState<Delivery | null>(null)
  const [returns, setReturns] = useState<Record<number, number>>({})
  const [collected, setCollected] = useState(0)
  const [result, setResult] = useState('')

  const load = () => getData<Delivery[]>('/deliveries').then((d) => setOpen(d.filter((x) => x.status === 'Open')))
  useEffect(() => { load() }, [])

  const settle = () => {
    if (!selected) return
    void run(async () => {
      const res = await postData<{ soldValue: number; remainingOnRepresentative: number }>('/deliveries/settle-return', {
        deliveryId: selected.id,
        collectedAmount: collected,
        items: selected.items.map((i) => ({ productId: i.productId, returnedQuantity: returns[i.productId] ?? 0 })),
      })
      setResult(`مباع: ${formatMoney(res.soldValue)} | متبقي على المندوب: ${formatMoney(res.remainingOnRepresentative)}`)
      setSelected(null)
      setCollected(0)
      setReturns({})
      await load()
    }, 'تم تسوية الإذن بنجاح')
  }

  return (
    <div>
      <div className="grid gap-6 lg:grid-cols-2">
        <Card>
          <CardTitle>إذون مفتوحة</CardTitle>
          <Select value={selected?.id ?? ''} onChange={(e) => setSelected(open.find((d) => d.id === +e.target.value) ?? null)}>
            <option value="">اختر إذناً</option>
            {open.map((d) => <option key={d.id} value={d.id}>{d.deliveryNumber} — {d.representativeName}</option>)}
          </Select>
        </Card>
        {selected && (
          <Card>
            <CardTitle>تسوية {selected.deliveryNumber}</CardTitle>
            <div className="space-y-3">
              {selected.items.map((i) => (
                <div key={i.productId} className="flex items-center justify-between gap-4">
                  <span>{i.productName} (مسلم: {i.quantity})</span>
                  <input type="number" className="w-24 rounded-lg border px-2 py-1" placeholder="مرتجع"
                    onChange={(e) => setReturns({ ...returns, [i.productId]: +e.target.value })} />
                </div>
              ))}
              <Input label="المبلغ المحصل" type="number" value={collected} onChange={(e) => setCollected(+e.target.value)} />
              <Button onClick={settle} loading={loading}>
                {loading ? 'جاري التسوية...' : 'تسوية'}
              </Button>
              {result && <p className="text-sm text-emerald-700">{result}</p>}
            </div>
          </Card>
        )}
      </div>
    </div>
  )
}
