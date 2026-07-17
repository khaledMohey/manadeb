import type { LucideIcon } from 'lucide-react'
import { cn, formatMoney } from '../../lib/utils'

const accents = {
  indigo: { grad: 'from-indigo-500 to-violet-600', glow: 'shadow-indigo-500/20', bar: 'bg-indigo-500' },
  emerald: { grad: 'from-emerald-500 to-teal-600', glow: 'shadow-emerald-500/20', bar: 'bg-emerald-500' },
  amber: { grad: 'from-amber-500 to-orange-500', glow: 'shadow-amber-500/20', bar: 'bg-amber-500' },
  rose: { grad: 'from-rose-500 to-pink-600', glow: 'shadow-rose-500/20', bar: 'bg-rose-500' },
}

export function StatCard({
  title,
  value,
  icon: Icon,
  trend,
  accent = 'indigo',
  delay = 0,
}: {
  title: string
  value: string | number
  icon: LucideIcon
  trend?: string
  accent?: keyof typeof accents
  delay?: number
}) {
  const a = accents[accent]
  const display = typeof value === 'number' ? formatMoney(value) : value

  return (
    <div
      className="glass-panel group relative overflow-hidden rounded-2xl p-5 transition hover:shadow-lg"
      style={{ animationDelay: `${delay}ms` }}
    >
      <div className={cn('absolute -left-6 -top-6 h-28 w-28 rounded-full bg-gradient-to-br opacity-[0.07]', a.grad)} />
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0">
          <p className="text-[13px] font-semibold text-slate-500">{title}</p>
          <p className="mt-2 truncate text-[26px] font-bold leading-none tracking-tight text-slate-900">{display}</p>
          {trend && <p className="mt-2 text-xs text-slate-400">{trend}</p>}
        </div>
        <div className={cn('flex h-12 w-12 shrink-0 items-center justify-center rounded-2xl bg-gradient-to-br text-white shadow-lg', a.grad, a.glow)}>
          <Icon size={22} strokeWidth={2} />
        </div>
      </div>
      <div className="mt-4 h-1 overflow-hidden rounded-full bg-slate-100">
        <div className={cn('h-full w-2/3 rounded-full opacity-60 transition-all group-hover:w-full', a.bar)} />
      </div>
    </div>
  )
}
