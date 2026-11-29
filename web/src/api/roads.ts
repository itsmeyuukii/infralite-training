import { api } from './client'
import type { ListQuery, Paged, Road, RoadInput } from './types'

export const roadsApi = {
  list: (q: ListQuery) => api.get<Paged<Road>>('/roads', { params: q }).then((r) => r.data),
  get: (id: number) => api.get<Road>(`/roads/${id}`).then((r) => r.data),
  create: (input: RoadInput) => api.post<Road>('/roads', input).then((r) => r.data),
  update: (id: number, input: RoadInput) => api.put<Road>(`/roads/${id}`, input).then((r) => r.data),
  remove: (id: number) => api.delete(`/roads/${id}`),
  /** Every road, for dropdowns. Fine for a training-sized table. */
  options: () => roadsApi.list({ page: 1, pageSize: 100 }).then((p) => p.items),
}
