import { useCallback, useEffect, useState } from 'react'
import { roadsApi } from '../../api/roads'
import { sectionsApi } from '../../api/sections'
import type { ListQuery, Road, Section } from '../../api/types'
import { ConfirmDelete } from '../../components/ConfirmDelete'
import { DataTable, type Column } from '../../components/DataTable'
import { ErrorBanner } from '../../components/Field'
import { Pager } from '../../components/Pager'
import { SearchBox } from '../../components/SearchBox'
import { usePagedList } from '../../hooks/usePagedList'
import { formatLength } from '../../utils/format'
import { LastChange } from './LastChange'
import { SectionForm } from './SectionForm'

export function SectionsTab() {
  const [roads, setRoads] = useState<Road[]>([])
  const [roadId, setRoadId] = useState(0)
  // useCallback: a new `load` (a different road) makes usePagedList reload.
  const load = useCallback((q: ListQuery) => sectionsApi.list({ ...q, roadId: roadId || undefined }), [roadId])
  const list = usePagedList(load)
  const [editing, setEditing] = useState<Section | 'new' | null>(null)
  const [deleting, setDeleting] = useState<Section | null>(null)
  const [notice, setNotice] = useState<string | null>(null)

  useEffect(() => {
    roadsApi.options().then(setRoads)
  }, [])

  const columns: Column<Section>[] = [
    { header: 'Section ID', cell: (s) => <span className="font-mono text-xs">{s.sectionCode}</span> },
    {
      header: 'Road',
      cell: (s) => (
        <div>
          <div className="font-mono text-xs">{s.roadCode}</div>
          <div className="text-xs text-slate-500">{s.roadName}</div>
        </div>
      ),
    },
    {
      header: 'DEO',
      cell: (s) => (
        <div>
          <div>{s.deoName}</div>
          <div className="text-xs text-slate-500">{s.regionName}</div>
        </div>
      ),
    },
    { header: 'Length', cell: (s) => formatLength(s.lengthM), className: 'text-right tabular-nums whitespace-nowrap' },
    { header: 'Bridges', cell: (s) => s.bridgeCount, className: 'text-right tabular-nums' },
    { header: 'Last change', cell: (s) => <LastChange row={s} /> },
    {
      header: 'Actions',
      className: 'text-right',
      cell: (s) => (
        <div className="flex justify-end gap-3 text-sm">
          <button className="link" onClick={() => setEditing(s)}>
            Edit
          </button>
          <button className="link-danger" onClick={() => setDeleting(s)}>
            Delete
          </button>
        </div>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-3">
      <div className="flex flex-wrap items-center gap-3">
        <SearchBox value={list.search} onChange={list.setSearch} placeholder="Search Section ID, road or DEO" />
        <select
          aria-label="Filter by road"
          className="input"
          value={roadId}
          onChange={(e) => {
            setRoadId(Number(e.target.value))
            list.setPage(1)
          }}
        >
          <option value={0}>All roads</option>
          {roads.map((r) => (
            <option key={r.id} value={r.id}>
              {r.roadCode} · {r.name}
            </option>
          ))}
        </select>
        <button className="btn-primary ml-auto" onClick={() => setEditing('new')}>
          Add section
        </button>
      </div>

      {notice && <div className="rounded border border-green-200 bg-green-50 px-3 py-2 text-sm text-green-800">{notice}</div>}
      <ErrorBanner message={list.error} />

      <DataTable columns={columns} rows={list.data?.items} rowKey={(s) => s.id} loading={list.loading} emptyText="No sections match." />
      {list.data && <Pager page={list.page} pageSize={list.data.pageSize} total={list.data.total} onPage={list.setPage} />}

      {editing && (
        <SectionForm
          section={editing === 'new' ? undefined : editing}
          roadId={roadId || undefined}
          onCancel={() => setEditing(null)}
          onSaved={(saved) => {
            setNotice(`Section ${saved.sectionCode} saved. Length: ${formatLength(saved.lengthM)}.`)
            setEditing(null)
            list.reload()
          }}
        />
      )}

      {deleting && (
        <ConfirmDelete
          title={`Delete section ${deleting.sectionCode}?`}
          message={`The ${formatLength(deleting.lengthM)} section of ${deleting.roadCode} will be removed. This can't be undone.`}
          onConfirm={() => sectionsApi.remove(deleting.id)}
          onCancel={() => setDeleting(null)}
          onDone={() => {
            setNotice(`Section ${deleting.sectionCode} deleted.`)
            setDeleting(null)
            list.reload()
          }}
        />
      )}
    </div>
  )
}
