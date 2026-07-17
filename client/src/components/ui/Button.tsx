import { cn } from '../../lib/utils'
import type { ButtonHTMLAttributes } from 'react'
import { Loader2 } from 'lucide-react'

type Variant = 'primary' | 'secondary' | 'ghost' | 'danger'

const variants: Record<Variant, string> = {
  primary: 'bg-gradient-to-r from-brand-600 to-violet-600 text-white shadow-md shadow-brand-500/25 hover:shadow-lg hover:brightness-105',
  secondary: 'border border-slate-200/90 bg-white text-slate-700 shadow-sm hover:border-brand-200 hover:bg-brand-50/50',
  ghost: 'text-slate-600 hover:bg-slate-100',
  danger: 'bg-gradient-to-r from-red-600 to-rose-600 text-white shadow-md hover:brightness-105',
}

export function Button({
  className,
  variant = 'primary',
  loading = false,
  children,
  disabled,
  ...props
}: ButtonHTMLAttributes<HTMLButtonElement> & { variant?: Variant; loading?: boolean }) {
  return (
    <button
      className={cn(
        'inline-flex items-center justify-center gap-2 rounded-xl px-4 py-2.5 text-sm font-bold transition-all disabled:opacity-50 disabled:pointer-events-none',
        variants[variant],
        loading && 'cursor-wait opacity-80',
        className
      )}
      disabled={disabled || loading}
      aria-busy={loading}
      {...props}
    >
      {loading && <Loader2 size={16} className="animate-spin" />}
      {children}
    </button>
  )
}
