import { useEffect, useState } from 'react'
import { getData, postData } from '../lib/api'
import { useAction } from '../lib/useAction'
import type { Product } from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Input, Select } from '../components/ui/Input'

export function Inventory() {
  const { loading, run } = useAction()
  const [products, setProducts] = useState<Product[]>([])
  const [productId, setProductId] = useState('')
  const [type, setType] = useState('1')
  const [qty, setQty] = useState(1)
  const [ref, setRef] = useState('')

  useEffect(() => { getData<Product[]>('/products').then(setProducts) }, [])

  const submit = () => run(async () => {
    await postData(`/products/${productId}/transaction`, { type: +type, quantity: qty, reference: ref, notes: '' })
    setQty(1)
    setRef('')
    setProducts(await getData<Product[]>('/products'))
  }, 'تم تسجيل الحركة')

  return (
    <div>
      <Card className="max-w-lg">
        <CardTitle>حركة جديدة</CardTitle>
        <div className="space-y-4">
          <Select label="المنتج" value={productId} onChange={(e) => setProductId(e.target.value)}>
            <option value="">اختر منتجاً</option>
            {products.map((p) => <option key={p.id} value={p.id}>{p.name} ({p.currentQuantity})</option>)}
          </Select>
          <Select label="نوع الحركة" value={type} onChange={(e) => setType(e.target.value)}>
            <option value="1">دخول</option>
            <option value="2">خروج</option>
            <option value="3">تسوية</option>
          </Select>
          <Input label="الكمية" type="number" value={qty} onChange={(e) => setQty(+e.target.value)} />
          <Input label="مرجع" value={ref} onChange={(e) => setRef(e.target.value)} />
          <Button onClick={submit} loading={loading} disabled={!productId}>
            {loading ? 'جاري التسجيل...' : 'تسجيل'}
          </Button>
        </div>
      </Card>
    </div>
  )
}
