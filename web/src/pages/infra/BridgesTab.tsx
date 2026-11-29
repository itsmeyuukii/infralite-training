import { useCallback, useEffect, useState } from 'react'
import { bridgesApi } from '../../api/bridges'
import { sectionsApi } from '../../api/sections'
import type { Bridge, ListQuery, Section } from '../../api/types'
import { ConfirmDelete } from '../../components/ConfirmDelete'
import { DataTable, type Column } from '../../components/DataTable'
import { ErrorBanner } from '../../components/Field'
import { Pager } from '../../components/Pager'
import { SearchBox } from '../../components/SearchBox'
import { usePagedList } from '../../hooks/usePagedList'
import { formatLength, formatNumber } from '../../utils/format'
import { BridgeForm } from './BridgeForm'
import { LastChange } from './LastChange'

export function BridgesTab() {
  const [sections, setSections] = useState<Section[]>([])
  const [sectionId, setSectionId] = useState(0)
  const load = useCallback((q: ListQuery) => bridgesApi.list({ ...q, roadSectionId: sectionId || undefined }), [sectionId])
  const list = usePagedList(load)
  const [editing, setEditing] = useState<Bridge | 'new' | null>(null)
  const [deleting, setDeleting] = useState<Bridge | null>(null)
  const [notice, setNotice] = useState<string | null>(null)

  useEffect(() => {
    sectionsApi.options().then(setSections)
  }, [])

  const columns: Column<Bridge>[] = [
    { header: 'Bridge ID', cell: (b) => <span className="font-mono text-xs">{b.bridgeCode}</span> },
    { header: 'Name', cell: (b) => b.name },
    {
      header: 'Section',
      cell: (b) => (
        <div>
          <div className="font-mono text-xs">{b.sectionCode}</div>
          <div className="text-xs text-slate-500">{b.roadCode}</div>
        </div>
      ),
    },
    { header: 'From', cell: (b) => formatLength(b.fromM), className: 'text-right tabular-nums whitespace-nowrap' },
    { header: 'Length', cell: (b) => `${formatNumber(b.lengthM)} m`, className: 'text-right tabular-nums whitespace-nowrap' },
    {
      header: 'Width / carriageway',
      cell: (b) => `${formatNumber(b.overallWidthM, 2)} / ${b.carriagewayM == null ? '–' : formatNumber(b.carriagewayM, 2)} m`,
      className: 'text-right tabular-nums whitespace-nowrap',
    },
    { header: 'Last change', cell: (b) => <LastChange row={b} /> },
    {
      header: 'Actions',
      className: 'text-right',
      cell: (b) => (
        <div className="flex justify-end gap-3 text-sm">
          <button className="link" onClick={() => setEditing(b)}>
            Edit
          </button>
          <button className="link-danger" onClick={() => setDeleting(b)}>
            Delete
          </button>
        </div>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-3">
      <div className="flex flex-wrap items-center gap-3">
        <SearchBox value={list.search} onChange={list.setSearch} placeholder="Search Bridge ID, name, section or road" />
        <select
          aria-label="Filter by section"
          className="input"
          value={sectionId}
          onChange={(e) => {
            setSectionId(Number(e.target.value))
            list.setPage(1)
          }}
        >
          <option value={0}>All sections</option>
          {sections.map((s) => (
            <option key={s.id} value={s.id}>
              {s.sectionCode}
            </option>
          ))}
        </select>
        <button className="btn-primary ml-auto" onClick={() => setEditing('new')}>
          Add bridge
        </button>
      </div>

      {notice && <div className="rounded border border-green-200 bg-green-50 px-3 py-2 text-sm text-green-800">{notice}</div>}
      <ErrorBanner message={list.error} />

      <DataTable columns={columns} rows={list.data?.items} rowKey={(b) => b.id} loading={list.loading} emptyText="No bridges match." />
      {list.data && <Pager page={list.page} pageSize={list.data.pageSize} total={list.data.total} onPage={list.setPage} />}

      {editing && (
        <BridgeForm
          bridge={editing === 'new' ? undefined : editing}
          roadSectionId={sectionId || undefined}
          onCancel={() => setEditing(null)}
          onSaved={(saved) => {
            setNotice(`Bridge ${saved.bridgeCode} saved.`)
            setEditing(null)
            list.reload()
          }}
        />
      )}

      {deleting && (
        <ConfirmDelete
          title={`Delete bridge ${deleting.bridgeCode}?`}
          message={`${deleting.name} on ${deleting.sectionCode} will be removed. This can't be undone.`}
          onConfirm={() => bridgesApi.remove(deleting.id)}
          onCancel={() => setDeleting(null)}
          onDone={() => {
            setNotice(`Bridge ${deleting.bridgeCode} deleted.`)
            setDeleting(null)
            list.reload()
          }}
        />
      )}
    </div>
  )
}
