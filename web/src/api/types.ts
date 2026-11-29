// The shapes the API sends and receives. Keep these in step with api/InfraLite.Api/Dtos.

export type Paged<T> = { items: T[]; total: number; page: number; pageSize: number }

export type ListQuery = { search?: string; page: number; pageSize: number }

export type Option = { id: number; name: string }
export type DeoOption = Option & { regionId: number; regionName: string }
export type Lookups = { classifications: Option[]; regions: Option[]; deos: DeoOption[] }

export type Audit = {
  createdBy: string
  createdDate: string
  updatedBy: string | null
  updatedDate: string | null
}

export type Road = Audit & {
  id: number
  roadCode: string
  name: string
  classificationId: number
  classificationName: string
  sectionCount: number
}

export type RoadInput = { roadCode: string; name: string; classificationId: number }

export type GeoPoint = { lat: number; lng: number }

export type Section = Audit & {
  id: number
  sectionCode: string
  roadId: number
  roadCode: string
  roadName: string
  deoId: number
  deoName: string
  regionName: string
  /** Metres, computed by the API from the path. */
  lengthM: number
  path: GeoPoint[]
  bridgeCount: number
}

export type SectionInput = { sectionCode: string; roadId: number; deoId: number; path: GeoPoint[] }

export type Bridge = Audit & {
  id: number
  bridgeCode: string
  name: string
  roadSectionId: number
  sectionCode: string
  roadCode: string
  sectionLengthM: number
  /** Chainage: metres from the start of the section to the start of the bridge. */
  fromM: number
  lengthM: number
  carriagewayM: number | null
  overallWidthM: number
  lat: number
  lng: number
}

/** Numbers are null when the box is empty, so the API can say "Enter the length". */
export type BridgeInput = {
  bridgeCode: string
  name: string
  roadSectionId: number
  fromM: number | null
  lengthM: number | null
  carriagewayM: number | null
  overallWidthM: number | null
  lat: number | null
  lng: number | null
}
