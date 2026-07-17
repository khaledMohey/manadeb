import { cn } from '../../lib/utils'
import type { InputHTMLAttributes } from 'react'

export function Input({ label, className, ...props }: InputHTMLAttributes<HTMLInputElement> & { label?: string }) {
  return (
    <label className="block">
      {label && <span className="mb-1.5 block text-sm font-semibold text-slate-600">{label}</span>}
      <input
        className={cn(
          'w-full rounded-xl border border-slate-200/90 bg-white px-4 py-2.5 text-sm shadow-sm outline-none transition placeholder:text-slate-400 focus:border-brand-400 focus:ring-4 focus:ring-brand-500/15',
          className
        )}
        {...props}
      />
    </label>
  )
}

export function Select({ label, children, className, ...props }: React.SelectHTMLAttributes<HTMLSelectElement> & { label?: string }) {
  return (
    <label className="block">
      {label && <span className="mb-1.5 block text-sm font-semibold text-slate-600">{label}</span>}
      <select
        className={cn(
          'w-full rounded-xl border border-slate-200/90 bg-white px-4 py-2.5 text-sm shadow-sm outline-none focus:border-brand-400 focus:ring-4 focus:ring-brand-500/15',
          className
        )}
        {...props}
      >
        {children}
      </select>
    </label>
  )
}
