import { CircleMarker, Tooltip } from 'react-leaflet'
import type { Bridge } from '../../api/types'

/** Draws bridges as small dots, with the Bridge ID shown on hover. */
export function BridgePoints({ bridges, color = '#64748b' }: { bridges: Bridge[]; color?: string }) {
  return (
    <>
      {bridges.map((b) => (
        <CircleMarker key={b.id} center={[b.lat, b.lng]} radius={6} pathOptions={{ color, weight: 2, fillColor: '#ffffff', fillOpacity: 1 }}>
          <Tooltip>
            {b.bridgeCode} · {b.name}
          </Tooltip>
        </CircleMarker>
      ))}
    </>
  )
}
