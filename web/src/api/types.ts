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
