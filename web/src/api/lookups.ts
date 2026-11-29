import { useEffect, useState } from 'react'
import { api } from './client'
import type { Lookups } from './types'

// Lookups never change while the app is open, so fetch them once and share the result.
let cached: Promise<Lookups> | null = null

export function getLookups(): Promise<Lookups> {
  cached ??= api.get<Lookups>('/lookups').then((r) => r.data)
  cached.catch(() => (cached = null)) // let the next call retry after a failure
  return cached
}

/** The dropdown values, or null while they load. */
export function useLookups(): Lookups | null {
  const [lookups, setLookups] = useState<Lookups | null>(null)
  useEffect(() => {
    getLookups().then(setLookups).catch(() => setLookups(null))
  }, [])
  return lookups
}
