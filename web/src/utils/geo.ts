// The same distance formulas as api/InfraLite.Api/Rules/GeoMath.cs, so the form can show the
// length while you draw. The API still computes the saved length itself.

export type LatLng = { lat: number; lng: number }

const EARTH_RADIUS_M = 6_371_000
const rad = (deg: number) => (deg * Math.PI) / 180

/** Great-circle distance between two points, in metres (haversine formula). */
export function distanceM(a: LatLng, b: LatLng): number {
  const dLat = rad(b.lat - a.lat)
  const dLng = rad(b.lng - a.lng)
  const h = Math.sin(dLat / 2) ** 2 + Math.cos(rad(a.lat)) * Math.cos(rad(b.lat)) * Math.sin(dLng / 2) ** 2
  return 2 * EARTH_RADIUS_M * Math.asin(Math.min(1, Math.sqrt(h)))
}

/** Length of a line through the points in order, in metres. */
export function pathLengthM(path: LatLng[]): number {
  let total = 0
  for (let i = 1; i < path.length; i++) total += distanceM(path[i - 1], path[i])
  return total
}

export type PathPosition = {
  /** Metres from the clicked point to the nearest spot on the line. */
  distanceM: number
  /** Metres along the line, from its first point, to that spot. This is the bridge's "From". */
  chainageM: number
  /** The nearest spot on the line. */
  snapped: LatLng
}

/**
 * Finds the nearest spot on a line to a point: the same algorithm as GeoMath.Locate in the API.
 * Each piece of the line is treated as flat around the point, which is accurate over a few km.
 */
export function snapToPath(path: LatLng[], point: LatLng): PathPosition | null {
  if (path.length === 0) return null
  if (path.length === 1) return { distanceM: distanceM(path[0], point), chainageM: 0, snapped: path[0] }

  // Metres east (x) and north (y) of the point.
  const mPerDegLat = (Math.PI / 180) * EARTH_RADIUS_M
  const mPerDegLng = mPerDegLat * Math.cos(rad(point.lat))
  const xy = (g: LatLng) => ({ x: (g.lng - point.lng) * mPerDegLng, y: (g.lat - point.lat) * mPerDegLat })

  let best: PathPosition | null = null
  let along = 0
  for (let i = 1; i < path.length; i++) {
    const a = path[i - 1]
    const b = path[i]
    const pa = xy(a)
    const pb = xy(b)
    const dx = pb.x - pa.x
    const dy = pb.y - pa.y
    const lengthSq = dx * dx + dy * dy

    // t = how far along this piece (0 = at a, 1 = at b) the nearest spot is.
    const t = lengthSq === 0 ? 0 : Math.min(1, Math.max(0, -(pa.x * dx + pa.y * dy) / lengthSq))
    const d = Math.hypot(pa.x + t * dx, pa.y + t * dy)
    const pieceLength = distanceM(a, b)

    if (!best || d < best.distanceM) {
      best = {
        distanceM: d,
        chainageM: along + t * pieceLength,
        snapped: { lat: round6(a.lat + t * (b.lat - a.lat)), lng: round6(a.lng + t * (b.lng - a.lng)) },
      }
    }
    along += pieceLength
  }
  return best
}

/** Leaflet wants [lat, lng] pairs. */
export const toTuple = (p: LatLng): [number, number] => [p.lat, p.lng]

/** 6 decimal places is about 10 cm: plenty, and it keeps the JSON short. */
export const round6 = (n: number) => Math.round(n * 1e6) / 1e6
