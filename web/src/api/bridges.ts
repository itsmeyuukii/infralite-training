import { api } from './client'
import type { Bridge, BridgeInput, ListQuery, Paged } from './types'

export type BridgeQuery = ListQuery & { roadSectionId?: number }

export const bridgesApi = {
  list: (q: BridgeQuery) => api.get<Paged<Bridge>>('/bridges', { params: q }).then((r) => r.data),
  get: (id: number) => api.get<Bridge>(`/bridges/${id}`).then((r) => r.data),
  create: (input: BridgeInput) => api.post<Bridge>('/bridges', input).then((r) => r.data),
  update: (id: number, input: BridgeInput) => api.put<Bridge>(`/bridges/${id}`, input).then((r) => r.data),
  remove: (id: number) => api.delete(`/bridges/${id}`),
  /** Every bridge on one section (to show them on the map). */
  onSection: (roadSectionId: number) => bridgesApi.list({ roadSectionId, page: 1, pageSize: 100 }).then((p) => p.items),
}
