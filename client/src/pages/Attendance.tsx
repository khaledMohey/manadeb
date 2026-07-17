import { useCallback, useEffect, useMemo, useState } from 'react'
import { LogIn, LogOut, Banknote, Clock, UserCheck } from 'lucide-react'
import { getData, postData } from '../lib/api'
import { useToast } from '../components/ui/Toast'
import type { AttendanceRecord, AttendanceSummary, Representative } from '../types'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Select, Input } from '../components/ui/Input'
import { Table, Th, Td } from '../components/ui/Table'
import { Badge } from '../components/ui/Badge'
import { formatMoney } from '../lib/utils'

function todayStatus(today: AttendanceRecord | null | undefined): 'none' | 'working' | 'done' {
  if (!today?.checkIn) return 'none'
  if (!today.checkOut) return 'working'
  return 'done'
}

export function Attendance() {
  const toast = useToast()
  const [reps, setReps] = useState<Representative[]>([])
  const [repId, setRepId] = useState('')
  const [records, setRecords] = useState<AttendanceRecord[]>([])
  const [today, setToday] = useState<AttendanceRecord | null>(null)
  const [summary, setSummary] = useState<AttendanceSummary | null>(null)
  const [year, setYear] = useState(new Date().getFullYear())
  const [month, setMonth] = useState(new Date().getMonth() + 1)
  const [msg, setMsg] = useState('')
  const [err, setErr] = useState('')
  const [busy, setBusy] = useState(false)

  const selectedRep = reps.find((r) => String(r.id) === repId)
  const status = todayStatus(today)

  useEffect(() => {
    getData<Representative[]>('/representatives').then(setReps).catch((e) => setErr(e.message))
  }, [])

  const refresh = useCallback(async () => {
    if (!repId) return
    setBusy(true)
    setErr('')
    try {
      const [list, t, sum] = await Promise.all([
        getData<AttendanceRecord[]>(`/attendance/${repId}`, { year, month }),
        getData<AttendanceRecord | null>(`/attendance/${repId}/today`),
        getData<AttendanceSummary>(`/attendance/${repId}/summary`, { year, month }),
      ])
      setRecords(list)
      setToday(t)
      setSummary(sum)
    } catch (e: unknown) {
      setErr(e instanceof Error ? e.message : 'تعذر الاتصال بالخادم — أعد تشغيل التطبيق')
    } finally {
      setBusy(false)
    }
  }, [repId, year, month])

  useEffect(() => {
    if (!repId) {
      setRecords([])
      setToday(null)
      setSummary(null)
      setMsg('')
      return
    }
    void refresh()
  }, [repId, year, month, refresh])

  const hint = useMemo(() => {
    if (!repId) return 'اختر المندوب أولاً'
    if (selectedRep && selectedRep.hourlyRate <= 0) return 'حدد سعر الساعة من شاشة المندوبين'
    if (status === 'none') return 'المندوب لم يسجّل حضوراً اليوم — اضغط «تسجيل حضور» عند وصوله'
    if (status === 'working') return 'المندوب بالعمل الآن — عند المغادرة اضغط «تسجيل انصراف» لحساب الساعات'
    return 'تم إغلاق يوم العمل — غداً سجّل حضوراً جديداً'
  }, [repId, selectedRep, status])

  const checkIn = async () => {
    if (!repId) return
    setBusy(true)
    setErr('')
    setMsg('')
    try {
      const r = await postData<AttendanceRecord>(`/attendance/${repId}/check-in`, {})
      setToday(r)
      toast.success(`تم تسجيل الحضور الساعة ${new Date(r.checkIn!).toLocaleTimeString('ar-EG', { hour: '2-digit', minute: '2-digit' })}`)
      await refresh()
    } catch (e: unknown) {
      setErr(e instanceof Error ? e.message : 'خطأ')
    } finally {
      setBusy(false)
    }
  }

  const checkOut = async () => {
    if (!repId) return
    setBusy(true)
    setErr('')
    setMsg('')
    try {
      const r = await postData<AttendanceRecord>(`/attendance/${repId}/check-out`, {})
      setToday(r)
      toast.success(`تم تسجيل الانصراف — عمل ${r.workHours.toFixed(2)} ساعة — مستحق اليوم ${formatMoney(r.dailyEarnings)}`)
      await refresh()
    } catch (e: unknown) {
      setErr(e instanceof Error ? e.message : 'خطأ')
    } finally {
      setBusy(false)
    }
  }

  const markPaid = async () => {
    if (!repId || !summary) return
    if (summary.unpaidAmount <= 0) {
      setErr('لا يوجد مبلغ معلّق للقبض')
      return
    }
    const ok = window.confirm(
      `تسجيل قبض ${formatMoney(summary.unpaidAmount)} للمندوب ${summary.representativeName} عن ${month}/${year}؟\nسيتم تصفير الرصيد المعلّق.`
    )
    if (!ok) return
    setBusy(true)
    setErr('')
    try {
      const s = await postData<AttendanceSummary>(`/attendance/${repId}/mark-paid?year=${year}&month=${month}`)
      setSummary(s)
      toast.success(`تم تسجيل القبض — الرصيد المعلّق أصبح ${formatMoney(s.unpaidAmount)}`)
      await refresh()
    } catch (e: unknown) {
      setErr(e instanceof Error ? e.message : 'خطأ')
    } finally {
      setBusy(false)
    }
  }

  const canCheckIn = !!repId && status === 'none' && (selectedRep?.hourlyRate ?? 0) > 0 && !busy
  const canCheckOut = !!repId && status === 'working' && !busy
  const canMarkPaid = !!repId && (summary?.unpaidAmount ?? 0) > 0 && !busy

  return (
    <div className="space-y-6">
      <Card>
        <CardTitle subtitle="1) اختر المندوب  2) حضور عند الوصول  3) انصراف عند المغادرة  4) قبض وتصفير الرصيد">
          الحضور والمرتبات
        </CardTitle>

        <div className="flex flex-wrap items-end gap-3">
          <Select
            label="المندوب"
            value={repId}
            onChange={(e) => { setRepId(e.target.value); setMsg(''); setErr('') }}
            className="min-w-[260px]"
          >
            <option value="">— اختر مندوباً —</option>
            {reps.filter((r) => r.isActive).map((r) => (
              <option key={r.id} value={r.id}>
                {r.name} ({formatMoney(r.hourlyRate)}/ساعة)
              </option>
            ))}
          </Select>
          <Input label="السنة" type="number" value={year} onChange={(e) => setYear(+e.target.value)} className="w-28" />
          <Input label="الشهر" type="number" min={1} max={12} value={month} onChange={(e) => setMonth(+e.target.value)} className="w-24" />
        </div>

        <div className={`mt-5 rounded-2xl border-2 p-5 ${status === 'working' ? 'border-amber-300 bg-amber-50' : status === 'done' ? 'border-emerald-300 bg-emerald-50' : 'border-slate-200 bg-slate-50'}`}>
          <p className="flex items-center gap-2 text-base font-bold text-slate-800">
            <UserCheck size={20} />
            {selectedRep?.name ?? 'لم يُختر مندوب'}
          </p>
          <p className="mt-2 text-sm text-slate-600">{hint}</p>
          {today?.checkIn && (
            <p className="mt-2 text-sm text-slate-700">
              حضور: {new Date(today.checkIn).toLocaleTimeString('ar-EG', { hour: '2-digit', minute: '2-digit' })}
              {today.checkOut && (
                <> · انصراف: {new Date(today.checkOut).toLocaleTimeString('ar-EG', { hour: '2-digit', minute: '2-digit' })}
                  · اليوم: <strong>{today.workHours.toFixed(2)}</strong> ساعة = <strong>{formatMoney(today.dailyEarnings)}</strong></>
              )}
            </p>
          )}
        </div>

        <div className="mt-5 flex flex-wrap gap-4">
          <Button
            className="min-h-[52px] min-w-[200px] px-8 text-base"
            onClick={checkIn}
            loading={busy && status === 'none'}
            disabled={!canCheckIn}
          >
            <LogIn size={22} /> {busy && status === 'none' ? 'جاري التسجيل...' : 'تسجيل حضور'}
          </Button>
          <Button
            variant="secondary"
            className="min-h-[52px] min-w-[200px] border-2 border-amber-400 bg-amber-50 px-8 text-base text-amber-900 hover:bg-amber-100"
            onClick={checkOut}
            loading={busy && status === 'working'}
            disabled={!canCheckOut}
          >
            <LogOut size={22} /> {busy && status === 'working' ? 'جاري التسجيل...' : 'تسجيل انصراف'}
          </Button>
          <Button
            variant="danger"
            className="min-h-[52px] min-w-[220px] px-8 text-base"
            onClick={markPaid}
            loading={busy && status === 'done'}
            disabled={!canMarkPaid}
          >
            <Banknote size={22} /> {busy && (summary?.unpaidAmount ?? 0) > 0 ? 'جاري التسجيل...' : 'تسجيل قبض (تصفير الرصيد)'}
          </Button>
        </div>

        {msg && <p className="mt-4 text-sm font-semibold text-emerald-700">{msg}</p>}
        {err && <p className="mt-4 text-sm font-semibold text-red-600">{err}</p>}
      </Card>

      {summary && repId && (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
          <Card>
            <p className="text-sm text-slate-500">أيام عمل مكتملة ({month}/{year})</p>
            <p className="text-2xl font-bold">{summary.workDays}</p>
          </Card>
          <Card>
            <p className="text-sm text-slate-500">إجمالي الساعات</p>
            <p className="text-2xl font-bold">{summary.totalHours.toFixed(2)}</p>
          </Card>
          <Card>
            <p className="text-sm text-slate-500">إجمالي المستحقات</p>
            <p className="text-2xl font-bold text-brand-600">{formatMoney(summary.totalAmount)}</p>
          </Card>
          <Card className="ring-2 ring-amber-400/60">
            <p className="text-sm font-medium text-amber-800">متبقي للقبض (ساعات / فلوس)</p>
            <p className="text-2xl font-bold text-amber-900">
              {summary.unpaidHours.toFixed(2)} س · {formatMoney(summary.unpaidAmount)}
            </p>
            {summary.isPaid && summary.paidDate && (
              <p className="mt-1 text-xs text-slate-500">
                آخر قبض: {new Date(summary.paidDate).toLocaleString('ar-EG')}
              </p>
            )}
          </Card>
        </div>
      )}

      <Card>
        <CardTitle subtitle={`سجل الشهر ${month}/${year}`}>
          <span className="flex items-center gap-2"><Clock size={18} /> السجل اليومي</span>
        </CardTitle>
        <Table>
          <thead>
            <tr>
              <Th>التاريخ</Th>
              <Th>حضور</Th>
              <Th>انصراف</Th>
              <Th>ساعات</Th>
              <Th>سعر الساعة</Th>
              <Th>المستحق</Th>
              <Th>الحالة</Th>
            </tr>
          </thead>
          <tbody>
            {records.length === 0 ? (
              <tr>
                <Td colSpan={7} className="py-10 text-center text-slate-400">
                  لا توجد سجلات — اختر المندوب واضغط «تسجيل حضور»
                </Td>
              </tr>
            ) : (
              records.map((r) => (
                <tr key={r.id} className="hover:bg-slate-50/80">
                  <Td>{new Date(r.workDate).toLocaleDateString('ar-EG')}</Td>
                  <Td>{r.checkIn ? new Date(r.checkIn).toLocaleTimeString('ar-EG', { hour: '2-digit', minute: '2-digit' }) : '—'}</Td>
                  <Td>{r.checkOut ? new Date(r.checkOut).toLocaleTimeString('ar-EG', { hour: '2-digit', minute: '2-digit' }) : '—'}</Td>
                  <Td className="font-semibold">{r.workHours.toFixed(2)}</Td>
                  <Td>{formatMoney(r.hourlyRate)}</Td>
                  <Td className="font-bold text-brand-600">{formatMoney(r.dailyEarnings)}</Td>
                  <Td>
                    {!r.checkIn ? <Badge variant="warning">لم يحضر</Badge>
                      : !r.checkOut ? <Badge variant="default">بالعمل</Badge>
                      : <Badge variant="success">مكتمل</Badge>}
                  </Td>
                </tr>
              ))
            )}
          </tbody>
        </Table>
      </Card>
    </div>
  )
}
