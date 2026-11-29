import { useCallback, useEffect, useState } from 'react'
import { toApiError } from '../api/errors'
import type { ListQuery, Paged } from '../api/types'

/**
 * Search + paging for a list screen. Give it a function that loads one page; it reloads
 * whenever the search, the page or `load` itself changes (wrap `load` in useCallback if it
 * depends on other state, e.g. a filter).
 */
export function usePagedList<T>(load: (q: ListQuery) => Promise<Paged<T>>, pageSize = 10) {
  const [search, setSearchText] = useState('')
  const [page, setPage] = useState(1)
  const [data, setData] = useState<Paged<T> | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [loading, setLoading] = useState(false)
  const [version, setVersion] = useState(0)

  useEffect(() => {
    let cancelled = false
    setLoading(true)
    load({ search: search || undefined, page, pageSize })
      .then((result) => {
        if (cancelled) return
        // Deleting the last row of the last page leaves that page empty: step back one page.
        if (result.items.length === 0 && result.page > 1) setPage(result.page - 1)
        setData(result)
        setError(null)
      })
      .catch((e) => !cancelled && setError(toApiError(e).message))
      .finally(() => !cancelled && setLoading(false))
    return () => {
      cancelled = true
    }
  }, [load, search, page, pageSize, version])

  /** A new search always starts from page 1. */
  const setSearch = useCallback((text: string) => {
    setSearchText(text)
    setPage(1)
  }, [])

  const reload = useCallback(() => setVersion((v) => v + 1), [])

  return { data, error, loading, search, setSearch, page, setPage, reload }
}
