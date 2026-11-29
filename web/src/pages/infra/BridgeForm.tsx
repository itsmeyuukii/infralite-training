import { useEffect, useMemo, useState, type FormEvent } from 'react'
import { bridgesApi } from '../../api/bridges'
import { toApiError } from '../../api/errors'
import { sectionsApi } from '../../api/sections'
import type { Bridge, BridgeInput, Section } from '../../api/types'
import { ErrorBanner, Field } from '../../components/Field'
import { BaseMap } from '../../components/map/BaseMap'
import { BridgePoints } from '../../components/map/BridgePoints'
import { PickPoint } from '../../components/map/PickPoint'
import { SectionLines } from '../../components/map/SectionLines'
import { Modal } from '../../components/Modal'
import { formatLength, formatNumber } from '../../utils/format'
import { snapToPath, type LatLng } from '../../utils/geo'

type Props = {
  bridge?: Bridge
  roadSectionId?: number
  onSaved: (bridge: Bridge) => void
  onCancel: () => void
}

// Number inputs are kept as text while typing ("12." is fine) and turned into numbers on save.
type FormState = {
  bridgeCode: string
  name: string
  roadSectionId: number
  fromM: string
  lengthM: string
  carriagewayM: string
  overallWidthM: string
  location: LatLng | null
}

const text = (n: number | null | undefined) => (n == null ? '' : String(n))
const num = (s: string) => (s.trim() === '' ? null : Number(s))

export function BridgeForm({ bridge, roadSectionId, onSaved, onCancel }: Props) {
  const [sections, setSections] = useState<Section[]>([])
  const [others, setOthers] = useState<Bridge[]>([])
  const [form, setForm] = useState<FormState>({
    bridgeCode: bridge?.bridgeCode ?? '',
    name: bridge?.name ?? '',
    roadSectionId: bridge?.roadSectionId ?? roadSectionId ?? 0,
    fromM: text(bridge?.fromM),
    lengthM: text(bridge?.lengthM),
    carriagewayM: text(bridge?.carriagewayM),
    overallWidthM: text(bridge?.overallWidthM),
    location: bridge ? { lat: bridge.lat, lng: bridge.lng } : null,
  })
  const [snapNote, setSnapNote] = useState<string | null>(null)
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [message, setMessage] = useState<string | null>(null)
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    sectionsApi.options().then(setSections)
  }, [])

  const section = sections.find((s) => s.id === form.roadSectionId)

  // The other bridges on the chosen section, so you can see what is already there.
  useEffect(() => {
    if (!form.roadSectionId) return setOthers([])
    bridgesApi.onSection(form.roadSectionId).then((all) => setOthers(all.filter((b) => b.id !== bridge?.id)))
  }, [form.roadSectionId, bridge?.id])

  const fitTo = useMemo(() => section?.path, [section])
  const set = <K extends keyof FormState>(key: K, value: FormState[K]) => setForm((f) => ({ ...f, [key]: value }))

  /** Snap the clicked spot onto the section and fill in From from where it lands. */
  function pick(clicked: LatLng) {
    if (!section) {
      setSnapNote('Choose a section first, then click on its line.')
      return
    }
    const pos = snapToPath(section.path, clicked)!
    setForm((f) => ({ ...f, location: pos.snapped, fromM: String(Math.round(pos.chainageM * 10) / 10) }))
    setSnapNote(`Snapped onto ${section.sectionCode}, ${formatNumber(pos.distanceM, 0)} m from where you clicked. From is now ${formatLength(pos.chainageM)}.`)
  }

  const from = num(form.fromM)
  const length = num(form.lengthM)
  const end = from != null && length != null ? from + length : null

  async function submit(e: FormEvent) {
    e.preventDefault()
    setSaving(true)
    const input: BridgeInput = {
      bridgeCode: form.bridgeCode,
      name: form.name,
      roadSectionId: form.roadSectionId,
      fromM: from,
      lengthM: length,
      carriagewayM: num(form.carriagewayM),
      overallWidthM: num(form.overallWidthM),
      lat: form.location?.lat ?? null,
      lng: form.location?.lng ?? null,
    }
    try {
      const saved = bridge ? await bridgesApi.update(bridge.id, input) : await bridgesApi.create(input)
      onSaved(saved)
    } catch (err) {
      const apiError = toApiError(err)
      setErrors(apiError.fieldErrors)
      setMessage(apiError.message)
      setSaving(false)
    }
  }

  return (
    <Modal title={bridge ? `Edit bridge ${bridge.bridgeCode}` : 'Add bridge'} onClose={onCancel} size="xl">
      <form onSubmit={submit} className="grid gap-5 md:grid-cols-[320px_1fr]" noValidate>
        <div className="flex flex-col gap-3">
          <ErrorBanner message={message} />
          <Field label="Road section" htmlFor="roadSectionId" error={errors.roadSectionId}>
            <select
              id="roadSectionId"
              className="input"
              value={form.roadSectionId}
              onChange={(e) => {
                set('roadSectionId', Number(e.target.value))
                set('location', null)
                setSnapNote(null)
              }}
            >
              <option value={0}>Choose…</option>
              {sections.map((s) => (
                <option key={s.id} value={s.id}>
                  {s.sectionCode} · {formatLength(s.lengthM)}
                </option>
              ))}
            </select>
          </Field>
          <div className="grid grid-cols-2 gap-3">
            <Field label="Bridge ID" htmlFor="bridgeCode" error={errors.bridgeCode}>
              <input id="bridgeCode" className="input uppercase" value={form.bridgeCode} onChange={(e) => set('bridgeCode', e.target.value)} />
            </Field>
            <Field label="Name" htmlFor="name" error={errors.name}>
              <input id="name" className="input" value={form.name} onChange={(e) => set('name', e.target.value)} />
            </Field>
            <Field label="From (m)" htmlFor="fromM" error={errors.fromM} hint="Filled in when you click the map.">
              <input id="fromM" className="input" inputMode="decimal" value={form.fromM} onChange={(e) => set('fromM', e.target.value)} />
            </Field>
            <Field label="Length (m)" htmlFor="lengthM" error={errors.lengthM}>
              <input id="lengthM" className="input" inputMode="decimal" value={form.lengthM} onChange={(e) => set('lengthM', e.target.value)} />
            </Field>
            <Field label="Overall width (m)" htmlFor="overallWidthM" error={errors.overallWidthM}>
              <input id="overallWidthM" className="input" inputMode="decimal" value={form.overallWidthM} onChange={(e) => set('overallWidthM', e.target.value)} />
            </Field>
            <Field label="Carriageway (m)" htmlFor="carriagewayM" error={errors.carriagewayM} hint="Optional">
              <input id="carriagewayM" className="input" inputMode="decimal" value={form.carriagewayM} onChange={(e) => set('carriagewayM', e.target.value)} />
            </Field>
          </div>
          {section && (
            <div className="rounded border border-slate-200 bg-slate-50 p-3 text-sm">
              <div className="flex justify-between">
                <span className="text-slate-500">Section length</span>
                <span className="tabular-nums">{formatLength(section.lengthM)}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-slate-500">Bridge ends at</span>
                <span className={`tabular-nums ${end != null && end > section.lengthM ? 'font-semibold text-red-700' : ''}`}>
                  {end == null ? '–' : formatLength(end)}
                </span>
              </div>
            </div>
          )}
          <div className="mt-auto flex justify-end gap-2">
            <button type="button" className="btn-secondary" onClick={onCancel}>
              Cancel
            </button>
            <button type="submit" className="btn-primary" disabled={saving}>
              {saving ? 'Saving…' : bridge ? 'Save changes' : 'Add bridge'}
            </button>
          </div>
        </div>

        <div className="flex min-w-0 flex-col gap-2">
          <p className="text-sm text-slate-600">
            {section ? `Click on the ${section.sectionCode} line to place the bridge. It snaps onto the line.` : 'Choose a road section to see it on the map.'}
          </p>
          <BaseMap heightClass="h-[460px]" fitTo={fitTo} className="map-draw">
            {section && <SectionLines sections={[section]} color="#24506b" dashed={false} />}
            <BridgePoints bridges={others} />
            <PickPoint point={form.location} onPick={pick} label={form.bridgeCode || 'New bridge'} />
          </BaseMap>
          {snapNote && !errors.location && <p className="text-xs text-slate-600">{snapNote}</p>}
          {errors.location && <p className="text-xs text-red-700">{errors.location}</p>}
        </div>
      </form>
    </Modal>
  )
}
