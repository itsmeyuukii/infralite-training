import { useState } from 'react'
import { roadsApi } from '../../api/roads'
import type { Road } from '../../api/types'
import { ConfirmDelete } from '../../components/ConfirmDelete'
import { DataTable, type Column } from '../../components/DataTable'
import { ErrorBanner } from '../../components/Field'
import { Pager } from '../../components/Pager'
import { SearchBox } from '../../components/SearchBox'
import { usePagedList } from '../../hooks/usePagedList'
import { LastChange } from './LastChange'
import { RoadForm } from './RoadForm'

export function RoadsTab() {
  const list = usePagedList(roadsApi.list)
  const [editing, setEditing] = useState<Road | 'new' | null>(null)
  const [deleting, setDeleting] = useState<Road | null>(null)
  const [notice, setNotice] = useState<string | null>(null)

  const columns: Column<Road>[] = [
    { header: 'Road ID', cell: (r) => <span className="font-mono text-xs">{r.roadCode}</span> },
    { header: 'Name', cell: (r) => r.name },
    { header: 'Classification', cell: (r) => r.classificationName },
    { header: 'Sections', cell: (r) => r.sectionCount, className: 'text-right tabular-nums' },
    { header: 'Last change', cell: (r) => <LastChange row={r} /> },
    {
      header: 'Actions',
      className: 'text-right',
      cell: (r) => (
        <div className="flex justify-end gap-3 text-sm">
          <button className="link" onClick={() => setEditing(r)}>
            Edit
          </button>
          <button className="link-danger" onClick={() => setDeleting(r)}>
            Delete
          </button>
        </div>
      ),
    },
  ]

  return (
    <div className="flex flex-col gap-3">
      <div className="flex flex-wrap items-center gap-3">
        <SearchBox value={list.search} onChange={list.setSearch} placeholder="Search Road ID or name" />
        <button className="btn-primary ml-auto" onClick={() => setEditing('new')}>
          Add road
        </button>
      </div>

      {notice && <div className="rounded border border-green-200 bg-green-50 px-3 py-2 text-sm text-green-800">{notice}</div>}
      <ErrorBanner message={list.error} />

      <DataTable columns={columns} rows={list.data?.items} rowKey={(r) => r.id} loading={list.loading} emptyText="No roads match your search." />
      {list.data && <Pager page={list.page} pageSize={list.data.pageSize} total={list.data.total} onPage={list.setPage} />}

      {editing && (
        <RoadForm
          road={editing === 'new' ? undefined : editing}
          onCancel={() => setEditing(null)}
          onSaved={(saved) => {
            setNotice(`Road ${saved.roadCode} saved.`)
            setEditing(null)
            list.reload()
          }}
        />
      )}

      {deleting && (
        <ConfirmDelete
          title={`Delete road ${deleting.roadCode}?`}
          message={`${deleting.name} will be removed. This can't be undone.`}
          onConfirm={() => roadsApi.remove(deleting.id)}
          onCancel={() => setDeleting(null)}
          onDone={() => {
            setNotice(`Road ${deleting.roadCode} deleted.`)
            setDeleting(null)
            list.reload()
          }}
        />
      )}
    </div>
  )
}
