import { CircleMarker, Polyline, useMapEvents } from 'react-leaflet'
import { round6, toTuple, type LatLng } from '../../utils/geo'

type Props = {
  path: LatLng[]
  /** Called with the clicked point. The parent adds it to the path. */
  onAdd: (point: LatLng) => void
  color?: string
}

/** Click the map to add points; the points are joined into a line in click order. */
export function DrawLine({ path, onAdd, color = '#24506b' }: Props) {
  useMapEvents({
    click: (e) => onAdd({ lat: round6(e.latlng.lat), lng: round6(e.latlng.lng) }),
  })

  return (
    <>
      {path.length > 1 && <Polyline positions={path.map(toTuple)} pathOptions={{ color, weight: 5 }} />}
      {path.map((p, i) => {
        const isEnd = i === 0 || i === path.length - 1
        return (
          <CircleMarker
            key={i}
            center={toTuple(p)}
            radius={isEnd ? 7 : 4}
            pathOptions={{ color, weight: 2, fillColor: i === 0 ? '#16a34a' : '#ffffff', fillOpacity: 1 }}
          />
        )
      })}
    </>
  )
}
