import { CircleMarker, Tooltip, useMapEvents } from 'react-leaflet'
import { round6, toTuple, type LatLng } from '../../utils/geo'

type Props = {
  point: LatLng | null
  /** Called with the clicked spot. The parent decides what to do with it (e.g. snap it to a line). */
  onPick: (point: LatLng) => void
  label?: string
}

/** Click the map to choose one point; it is shown as a yellow dot. */
export function PickPoint({ point, onPick, label }: Props) {
  useMapEvents({
    click: (e) => onPick({ lat: round6(e.latlng.lat), lng: round6(e.latlng.lng) }),
  })

  if (!point) return null
  return (
    <CircleMarker center={toTuple(point)} radius={9} pathOptions={{ color: '#1d2427', weight: 2, fillColor: '#e0a100', fillOpacity: 1 }}>
      {label && (
        <Tooltip permanent direction="top" offset={[0, -10]}>
          {label}
        </Tooltip>
      )}
    </CircleMarker>
  )
}
