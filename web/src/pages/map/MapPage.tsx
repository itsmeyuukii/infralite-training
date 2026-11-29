import L from 'leaflet'
import { useEffect, useMemo, useState } from 'react'
import { GeoJSON } from 'react-leaflet'
import { toApiError } from '../../api/errors'
import { geojsonApi, type BridgeProps, type NetworkGeoJson, type SectionProps } from '../../api/geojson'
import { ErrorBanner } from '../../components/Field'
import { BaseMap } from '../../components/map/BaseMap'
import { formatLength, formatNumber } from '../../utils/format'
import type { LatLng } from '../../utils/geo'

/** One colour per road classification. */
const CLASS_COLORS: Record<string, string> = {
  'National Primary': '#b91c1c',
  'National Secondary': '#24506b',
  'National Tertiary': '#15803d',
}
const colorFor = (classification: string) => CLASS_COLORS[classification] ?? '#64748b'

/** Popups are HTML strings, so escape anything that came from the database. */
const esc = (s: unknown) =>
  String(s ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[c]!)

function sectionPopup(p: SectionProps) {
  return `<strong>${esc(p.sectionCode)}</strong><br>${esc(p.roadCode)} · ${esc(p.roadName)}<br>
    ${esc(p.classification)}<br>${esc(p.deo)}, ${esc(p.region)}<br>
    Length: ${esc(formatLength(p.lengthM))} · Bridges: ${p.bridgeCount}`
}

function bridgePopup(p: BridgeProps) {
  return `<strong>${esc(p.bridgeCode)}</strong> · ${esc(p.name)}<br>On ${esc(p.sectionCode)} (${esc(p.roadCode)})<br>
    From ${esc(formatLength(p.fromM))}, ${esc(formatNumber(p.lengthM))} m long<br>
    Width ${esc(formatNumber(p.overallWidthM, 2))} m${p.carriagewayM == null ? '' : `, carriageway ${esc(formatNumber(p.carriagewayM, 2))} m`}`
}

/** Every road section and bridge, loaded from GET /api/geojson and drawn with Leaflet's GeoJSON layer. */
export function MapPage() {
  const [data, setData] = useState<NetworkGeoJson | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    geojsonApi
      .network()
      .then(setData)
      .catch((e) => setError(toApiError(e).message))
  }, [])

  // Every coordinate, turned from GeoJSON's [lng, lat] into {lat, lng}, to zoom the map to the data.
  const allPoints = useMemo<LatLng[]>(() => {
    if (!data) return []
    return data.features.flatMap((f) => {
      if (f.geometry.type === 'Point') return [{ lat: f.geometry.coordinates[1], lng: f.geometry.coordinates[0] }]
      if (f.geometry.type === 'LineString') return f.geometry.coordinates.map(([lng, lat]) => ({ lat, lng }))
      return []
    })
  }, [data])

  const sectionCount = data?.features.filter((f) => f.properties.kind === 'section').length ?? 0
  const bridgeCount = data?.features.filter((f) => f.properties.kind === 'bridge').length ?? 0

  return (
    <div className="flex flex-col gap-3">
      <div className="flex flex-wrap items-end gap-4">
        <div>
          <h1 className="text-xl font-semibold">Network map</h1>
          <p className="text-sm text-slate-500">
            {data ? `${sectionCount} road sections and ${bridgeCount} bridges. Click one for details.` : 'Loading…'}
          </p>
        </div>
        <div className="ml-auto flex flex-wrap items-center gap-4 text-xs text-slate-600">
          {Object.entries(CLASS_COLORS).map(([name, color]) => (
            <span key={name} className="flex items-center gap-1.5">
              <span className="inline-block h-1 w-5 rounded" style={{ background: color }} />
              {name}
            </span>
          ))}
          <span className="flex items-center gap-1.5">
            <span className="inline-block size-3 rounded-full border-2 border-slate-700 bg-white" />
            Bridge
          </span>
          <a className="link" href="/api/geojson" target="_blank" rel="noreferrer">
            Open the GeoJSON
          </a>
        </div>
      </div>
      <ErrorBanner message={error} />
      <BaseMap heightClass="h-[calc(100vh-190px)] min-h-96" fitTo={allPoints}>
        {data && (
          <GeoJSON
            data={data}
            style={(f) => ({ color: colorFor(f?.properties.classification ?? ''), weight: 5, opacity: 0.9 })}
            pointToLayer={(f, latlng) =>
              L.circleMarker(latlng, {
                radius: 7,
                color: colorFor(f.properties.classification),
                weight: 3,
                fillColor: '#ffffff',
                fillOpacity: 1,
              })
            }
            onEachFeature={(f, layer) => {
              const p = f.properties
              layer.bindPopup(p.kind === 'section' ? sectionPopup(p) : bridgePopup(p))
              layer.bindTooltip(p.kind === 'section' ? p.sectionCode : p.bridgeCode, { sticky: true })
            }}
          />
        )}
      </BaseMap>
    </div>
  )
}
