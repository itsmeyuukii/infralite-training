import type { Audit } from '../../api/types'
import { formatDateTime } from '../../utils/format'

/** "29 Nov 2026, 3:53 PM · trainee": the latest of created / updated. */
export function LastChange({ row }: { row: Audit }) {
  const date = row.updatedDate ?? row.createdDate
  const by = row.updatedBy ?? row.createdBy
  return (
    <span className="whitespace-nowrap text-xs text-slate-500">
      {formatDateTime(date)} · {by}
    </span>
  )
}
