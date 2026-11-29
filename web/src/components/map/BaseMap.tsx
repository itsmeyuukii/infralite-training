import { useEffect, type ReactNode } from 'react'
import { MapContainer, TileLayer, useMap } from 'react-leaflet'
import { toTuple, type LatLng } from '../../utils/geo'

/** Roughly the middle of Mindanao, where the sample data is. */
const MINDANAO: [number, number] = [7.6, 124.8]

type Props = {
  children?: ReactNode
  /** Tailwind height class, e.g. "h-96". */
  heightClass?: string
  /** Zoom the map to these points when they change. */
  fitTo?: LatLng[]
  /** Extra class on the map, e.g. "map-draw" for a crosshair cursor. */
  className?: string
}

/** A Leaflet map with OpenStreetMap tiles. Put layers (lines, points) inside it as children. */
export function BaseMap({ children, heightClass = 'h-96', fitTo, className = '' }: Props) {
  return (
    <MapContainer
      center={MINDANAO}
      zoom={7}
      scrollWheelZoom
      className={`${heightClass} ${className} w-full rounded border border-slate-200`}
    >
      <TileLayer
        attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
        url="https://tile.openstreetmap.org/{z}/{x}/{y}.png"
        maxZoom={19}
      />
      <KeepSized />
      {fitTo && <FitTo points={fitTo} />}
      {children}
    </MapContainer>
  )
}

/**
 * Leaflet measures its box once, when it starts. Inside a dialog that box is still settling, so
 * the map would load tiles for the wrong size and stay grey. Re-measure whenever the box resizes.
 */
function KeepSized() {
  const map = useMap()
  useEffect(() => {
    const observer = new ResizeObserver(() => map.invalidateSize())
    observer.observe(map.getContainer())
    return () => observer.disconnect()
  }, [map])
  return null
}

function FitTo({ points }: { points: LatLng[] }) {
  const map = useMap()
  // Compare by value, so a new array with the same points does not move the map.
  const key = JSON.stringify(points)

  useEffect(() => {
    if (points.length === 1) map.setView(toTuple(points[0]), 15)
    else if (points.length > 1) map.fitBounds(points.map(toTuple), { padding: [30, 30], maxZoom: 16 })
  }, [key, map]) // `points` is left out on purpose: `key` already stands for it

  return null
}
