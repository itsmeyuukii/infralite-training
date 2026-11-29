import type { FeatureCollection, Geometry } from 'geojson'
import { api } from './client'

export type SectionProps = {
  kind: 'section'
  id: number
  sectionCode: string
  roadCode: string
  roadName: string
  classification: string
  deo: string
  region: string
  lengthM: number
  bridgeCount: number
}

export type BridgeProps = {
  kind: 'bridge'
  id: number
  bridgeCode: string
  name: string
  sectionCode: string
  roadCode: string
  classification: string
  fromM: number
  lengthM: number
  overallWidthM: number
  carriagewayM: number | null
}

export type NetworkGeoJson = FeatureCollection<Geometry, SectionProps | BridgeProps>

export const geojsonApi = {
  network: () => api.get<NetworkGeoJson>('/geojson').then((r) => r.data),
}
