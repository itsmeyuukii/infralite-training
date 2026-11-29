import { api } from './client'
import type { ListQuery, Paged, Section, SectionInput } from './types'

export type SectionQuery = ListQuery & { roadId?: number }

export const sectionsApi = {
  list: (q: SectionQuery) => api.get<Paged<Section>>('/road-sections', { params: q }).then((r) => r.data),
  get: (id: number) => api.get<Section>(`/road-sections/${id}`).then((r) => r.data),
  create: (input: SectionInput) => api.post<Section>('/road-sections', input).then((r) => r.data),
  update: (id: number, input: SectionInput) => api.put<Section>(`/road-sections/${id}`, input).then((r) => r.data),
  remove: (id: number) => api.delete(`/road-sections/${id}`),
  /** Every section of one road (for drawing its neighbours on the map). */
  ofRoad: (roadId: number) => sectionsApi.list({ roadId, page: 1, pageSize: 100 }).then((p) => p.items),
  /** Every section, for dropdowns. Fine for a training-sized table. */
  options: () => sectionsApi.list({ page: 1, pageSize: 100 }).then((p) => p.items),
}
