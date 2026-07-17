import { useEffect, useMemo, useState, Fragment } from 'react'
import { Download, FileSpreadsheet, Plus, Trash2 } from 'lucide-react'
import { downloadFile, getData, postData } from '../lib/api'
import { useAuth } from '../lib/auth'
import { useAction } from '../lib/useAction'
import type { Customer, InvoiceListItem, Product, RepresentativeStock } from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Input, Select } from '../components/ui/Input'
import { Table, Th, Td } from '../components/ui/Table'
import { Badge } from '../components/ui/Badge'
import { formatDate, formatMoney } from '../lib/utils'

type Line = {
  stockId?: number
  productId: number
  productName: string
  quantity: number
  unitPrice: number
  available: number
  batchNumber?: string
}

/** 1 = لحظي, 3 = آجل */
type PayTiming = 'instant' | 'credit'
/** عند اللحظي فقط: 1 كاش أو 2 انستا باي */
type InstantChannel = '1' | '2'

export function Invoices() {
  const { user, isAdmin, isRep } = useAuth()
  const { loading, run } = useAction()
  const [merchants, setMerchants] = useState<Customer[]>([])
  const [warehouseProducts, setWarehouseProducts] = useState<Product[]>([])
  const [repStock, setRepStock] = useState<RepresentativeStock[]>([])
  const [invoices, setInvoices] = useState<InvoiceListItem[]>([])
  const [customerId, setCustomerId] = useState('')
  const [productId, setProductId] = useState('')
  const [stockId, setStockId] = useState('')
  const [qty, setQty] = useState(1)
  const [lines, setLines] = useState<Line[]>([])
  const [payTiming, setPayTiming] = useState<PayTiming>('instant')
  const [instantChannel, setInstantChannel] = useState<InstantChannel>('1')
  const [paid, setPaid] = useState(0)
  const [err, setErr] = useState('')
  const [expandedId, setExpandedId] = useState<number | null>(null)

  const total = useMemo(() => lines.reduce((s, l) => s + l.quantity * l.unitPrice, 0), [lines])
  const paymentMethod = payTiming === 'credit' ? 3 : +instantChannel

  const loadInvoices = async () => {
    const params = isRep && user?.representativeId
      ? { representativeId: user.representativeId }
      : undefined
    setInvoices(await getData<InvoiceListItem[]>('/invoices', params))
  }

  const loadSources = async () => {
    setMerchants(await getData<Customer[]>('/customers'))
    if (isRep && user?.representativeId) {
      setRepStock(await getData<RepresentativeStock[]>(`/representatives/${user.representativeId}/stock`))
    } else {
      setWarehouseProducts(await getData<Product[]>('/products'))
    }
  }

  useEffect(() => {
    loadInvoices().catch((e) => setErr(e.message))
    loadSources().catch((e) => setErr(e.message))
  }, [user?.representativeId, isRep])

  useEffect(() => {
    if (payTiming === 'credit') setPaid(0)
  }, [payTiming])

  const addLine = () => {
    if (qty <= 0) return
    if (isRep) {
      const lot = repStock.find((x) => x.id === +stockId)
      if (!lot) return
      if (lot.quantity < qty) {
        setErr(`الكمية غير كافية في الدفعة (المتاح: ${lot.quantity})`)
        return
      }
      setErr('')
      const existing = lines.find((l) => l.stockId === lot.id)
      if (existing) {
        setLines(lines.map((l) => l.stockId === lot.id ? { ...l, quantity: l.quantity + qty } : l))
      } else {
        setLines([...lines, {
          stockId: lot.id,
          productId: lot.productId,
          productName: `${lot.productName}${lot.batchNumber ? ` (${lot.batchNumber})` : ''}`,
          quantity: qty,
          unitPrice: lot.salePrice,
          available: lot.quantity,
          batchNumber: lot.batchNumber ?? undefined,
        }])
      }
      setQty(1)
      return
    }

    const p = warehouseProducts.find((x) => x.id === +productId)
    if (!p) return
    if (p.currentQuantity < qty) {
      setErr(`الكمية غير كافية (المتاح: ${p.currentQuantity})`)
      return
    }
    setErr('')
    const existing = lines.find((l) => l.productId === p.id && !l.stockId)
    if (existing) {
      setLines(lines.map((l) => (l.productId === p.id && !l.stockId) ? { ...l, quantity: l.quantity + qty } : l))
    } else {
      setLines([...lines, {
        productId: p.id,
        productName: p.name,
        quantity: qty,
        unitPrice: p.salePrice,
        available: p.currentQuantity,
      }])
    }
    setQty(1)
  }

  const create = () => run(async () => {
    setErr('')
    let paidAmount = paid
    if (payTiming === 'credit') paidAmount = 0
    else if (paidAmount <= 0) paidAmount = total

    await postData('/invoices', {
      customerId: +customerId,
      representativeId: isRep ? user?.representativeId : null,
      items: lines.map((l) => ({
        productId: l.productId,
        representativeStockId: l.stockId ?? null,
        quantity: l.quantity,
        unitPrice: l.unitPrice,
      })),
      discount: 0,
      paidAmount,
      paymentMethod,
    })
    setLines([])
    setPaid(0)
    setCustomerId('')
    setStockId('')
    setProductId('')
    setPayTiming('instant')
    setInstantChannel('1')
    await loadInvoices()
    await loadSources()
  }, 'تم إنشاء الفاتورة')

  const exportInv = async (id: number, format: 'pdf' | 'excel') => {
    await downloadFile(`/invoices/${id}/export?format=${format}`, `invoice-${id}.${format === 'pdf' ? 'pdf' : 'xlsx'}`)
  }

  return (
    <div className="space-y-6">
      <Card>
        <CardTitle subtitle={isRep ? 'من البضاعة اللي معاك للمندوب' : 'من مخزن المنتجات أو تسجيل فاتورة عامة'}>
          فاتورة تاجر جديدة
        </CardTitle>
        <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-4">
          <Select label="التاجر" value={customerId} onChange={(e) => setCustomerId(e.target.value)}>
            <option value="">اختر تاجراً</option>
            {merchants.map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
          </Select>
          {isRep ? (
            <Select label="المنتج / الدفعة" value={stockId} onChange={(e) => setStockId(e.target.value)}>
              <option value="">اختر من بضاعتك</option>
              {repStock.map((s) => (
                <option key={s.id} value={s.id}>
                  {s.productName} | {s.batchNumber ?? 'بدون دفعة'} | بيع {s.salePrice} | متاح {s.quantity}
                </option>
              ))}
            </Select>
          ) : (
            <Select label="المنتج" value={productId} onChange={(e) => setProductId(e.target.value)}>
              <option value="">اختر منتجاً</option>
              {warehouseProducts.map((p) => (
                <option key={p.id} value={p.id}>
                  {p.name} (متاح: {p.currentQuantity})
                </option>
              ))}
            </Select>
          )}
          <Input label="الكمية" type="number" value={qty} onChange={(e) => setQty(+e.target.value)} />
          <div className="flex items-end">
            <Button variant="secondary" className="w-full" onClick={addLine} disabled={isRep ? !stockId : !productId}>
              <Plus size={16} /> إضافة
            </Button>
          </div>
        </div>

        {lines.length > 0 && (
          <div className="mt-4 space-y-4">
            <Table>
              <thead>
                <tr><Th>المنتج</Th><Th>الكمية</Th><Th>السعر</Th><Th>الإجمالي</Th><Th>{' '}</Th></tr>
              </thead>
              <tbody>
                {lines.map((l) => (
                  <tr key={l.stockId ?? `p-${l.productId}`}>
                    <Td className="font-medium">{l.productName}</Td>
                    <Td>{l.quantity}</Td>
                    <Td>{formatMoney(l.unitPrice)}</Td>
                    <Td className="font-bold">{formatMoney(l.quantity * l.unitPrice)}</Td>
                    <Td>
                      <button
                        className="text-slate-400 hover:text-red-600"
                        onClick={() => setLines(lines.filter((x) => (l.stockId ? x.stockId !== l.stockId : x.productId !== l.productId || !!x.stockId)))}
                      >
                        <Trash2 size={16} />
                      </button>
                    </Td>
                  </tr>
                ))}
              </tbody>
            </Table>

            <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-4">
              <Select
                label="نوع الدفع"
                value={payTiming}
                onChange={(e) => setPayTiming(e.target.value as PayTiming)}
              >
                <option value="instant">دفع لحظي</option>
                <option value="credit">آجل</option>
              </Select>

              {payTiming === 'instant' && (
                <Select
                  label="طريقة الدفع اللحظي"
                  value={instantChannel}
                  onChange={(e) => setInstantChannel(e.target.value as InstantChannel)}
                >
                  <option value="1">كاش</option>
                  <option value="2">انستا باي</option>
                </Select>
              )}

              <Input
                label="المبلغ المدفوع (جزئي أو كامل)"
                type="number"
                value={paid}
                onChange={(e) => setPaid(+e.target.value)}
                disabled={payTiming === 'credit'}
              />
              <div className="flex flex-col justify-end gap-1">
                <p className="text-sm text-slate-500">إجمالي الفاتورة: <b>{formatMoney(total)}</b></p>
                <p className="text-xs text-slate-400">
                  {payTiming === 'credit'
                    ? 'آجل — المبلغ يضاف على حساب التاجر'
                    : paid > 0 && paid < total
                      ? 'دفع جزئي — المتبقي على حساب التاجر'
                      : 'دفع كامل أو اترك المدفوع فاضي لاعتباره كامل'}
                </p>
              </div>
            </div>

            <Button onClick={create} loading={loading} disabled={!customerId || lines.length === 0}>
              {loading ? 'جاري إنشاء الفاتورة...' : 'إنشاء الفاتورة'}
            </Button>
          </div>
        )}
        {err && <p className="mt-3 text-sm text-red-600">{err}</p>}
      </Card>

      <Card>
        <CardTitle subtitle={isAdmin ? 'كل الفواتير مع اسم المندوب' : 'فواتيرك فقط'}>سجل الفواتير</CardTitle>
        <Table>
          <thead>
            <tr>
              <Th>رقم</Th>
              <Th>التاريخ</Th>
              <Th>التاجر</Th>
              {isAdmin && <Th>المندوب</Th>}
              <Th>الدفع</Th>
              <Th>الإجمالي</Th>
              <Th>مدفوع</Th>
              <Th>متبقي</Th>
              <Th>حالة</Th>
              <Th>تصدير</Th>
            </tr>
          </thead>
          <tbody>
            {invoices.length === 0 ? (
              <tr><Td colSpan={isAdmin ? 10 : 9} className="py-8 text-center text-slate-400">لا توجد فواتير</Td></tr>
            ) : invoices.map((inv) => (
              <Fragment key={inv.id}>
                <tr className="cursor-pointer hover:bg-slate-50" onClick={() => setExpandedId(expandedId === inv.id ? null : inv.id)}>
                  <Td className="font-mono text-xs">{inv.invoiceNumber}</Td>
                  <Td>{formatDate(inv.invoiceDate)}</Td>
                  <Td className="font-medium">{inv.customerName}</Td>
                  {isAdmin && <Td>{inv.representativeName || '—'}</Td>}
                  <Td>{inv.paymentMethodLabel}</Td>
                  <Td className="font-bold">{formatMoney(inv.total)}</Td>
                  <Td>{formatMoney(inv.paidAmount)}</Td>
                  <Td className={inv.remaining > 0 ? 'text-rose-600 font-semibold' : ''}>{formatMoney(inv.remaining)}</Td>
                  <Td>
                    <Badge variant={inv.status === 'Paid' ? 'success' : inv.status === 'Partial' ? 'warning' : 'danger'}>
                      {inv.status === 'Paid' ? 'مدفوعة' : inv.status === 'Partial' ? 'جزئية' : 'آجلة'}
                    </Badge>
                  </Td>
                  <Td>
                    <div className="flex gap-1" onClick={(e) => e.stopPropagation()}>
                      <button className="rounded-lg p-1.5 text-slate-500 hover:bg-slate-100 hover:text-brand-600" title="PDF" onClick={() => exportInv(inv.id, 'pdf')}>
                        <Download size={16} />
                      </button>
                      <button className="rounded-lg p-1.5 text-slate-500 hover:bg-slate-100 hover:text-emerald-600" title="Excel" onClick={() => exportInv(inv.id, 'excel')}>
                        <FileSpreadsheet size={16} />
                      </button>
                    </div>
                  </Td>
                </tr>
                {expandedId === inv.id && (
                  <tr>
                    <Td colSpan={isAdmin ? 10 : 9} className="bg-slate-50/80">
                      <Table>
                        <thead>
                          <tr><Th>المنتج</Th><Th>الكمية</Th><Th>السعر</Th><Th>الإجمالي</Th></tr>
                        </thead>
                        <tbody>
                          {inv.items.map((item) => (
                            <tr key={`${inv.id}-${item.productId}`}>
                              <Td>{item.productName}</Td>
                              <Td>{item.quantity}</Td>
                              <Td>{formatMoney(item.unitPrice)}</Td>
                              <Td className="font-bold">{formatMoney(item.totalPrice)}</Td>
                            </tr>
                          ))}
                        </tbody>
                      </Table>
                    </Td>
                  </tr>
                )}
              </Fragment>
            ))}
          </tbody>
        </Table>
      </Card>
    </div>
  )
}
