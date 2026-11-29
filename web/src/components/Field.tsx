import type { ReactNode } from 'react'

type Props = {
  label: string
  htmlFor: string
  error?: string
  hint?: string
  children: ReactNode
}

/** A label, the input passed as children, and the API's error message for that field. */
export function Field({ label, htmlFor, error, hint, children }: Props) {
  return (
    <div className="flex flex-col gap-1">
      <label htmlFor={htmlFor} className="text-sm font-medium text-slate-700">
        {label}
      </label>
      {children}
      {hint && !error && <p className="text-xs text-slate-500">{hint}</p>}
      {error && <p className="text-xs text-red-700">{error}</p>}
    </div>
  )
}

/** A red banner for an error that belongs to the whole form or page. */
export function ErrorBanner({ message }: { message: string | null }) {
  if (!message) return null
  return <div className="rounded border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-800">{message}</div>
}
