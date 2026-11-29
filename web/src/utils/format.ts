/** "29 Nov 2026, 3:53 PM" in the viewer's time zone. */
export function formatDateTime(iso: string): string {
  return new Date(iso).toLocaleString('en-PH', { dateStyle: 'medium', timeStyle: 'short' })
}

/** 845.2 → "845.2 m", 12345.6 → "12.35 km". */
export function formatLength(metres: number): string {
  return metres >= 1000
    ? `${(metres / 1000).toLocaleString('en-PH', { maximumFractionDigits: 2 })} km`
    : `${metres.toLocaleString('en-PH', { maximumFractionDigits: 1 })} m`
}

/** 1234.5 → "1,234.5" */
export function formatNumber(n: number, digits = 1): string {
  return n.toLocaleString('en-PH', { maximumFractionDigits: digits })
}
