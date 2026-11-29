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

/** Leaflet wants [lat, lng] pairs. */
export const toTuple = (p: LatLng): [number, number] => [p.lat, p.lng]

/** 6 decimal places is about 10 cm: plenty, and it keeps the JSON short. */
export const round6 = (n: number) => Math.round(n * 1e6) / 1e6
