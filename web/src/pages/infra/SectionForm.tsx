import { useEffect, useMemo, useState, type FormEvent } from 'react'
import { toApiError } from '../../api/errors'
import { useLookups } from '../../api/lookups'
import { roadsApi } from '../../api/roads'
import { sectionsApi } from '../../api/sections'
import type { Road, Section, SectionInput } from '../../api/types'
import { DeoSelect } from '../../components/DeoSelect'
import { ErrorBanner, Field } from '../../components/Field'
import { BaseMap } from '../../components/map/BaseMap'
import { DrawLine } from '../../components/map/DrawLine'
import { SectionLines } from '../../components/map/SectionLines'
import { Modal } from '../../components/Modal'
import { formatLength } from '../../utils/format'
import { pathLengthM } from '../../utils/geo'

type Props = {
  section?: Section
  /** Pre-select a road when adding from a filtered list. */
  roadId?: number
  onSaved: (section: Section) => void
  onCancel: () => void
}

export function SectionForm({ section, roadId, onSaved, onCancel }: Props) {
  const lookups = useLookups()
  const [roads, setRoads] = useState<Road[]>([])
  const [neighbours, setNeighbours] = useState<Section[]>([])
  const [form, setForm] = useState<SectionInput>({
    sectionCode: section?.sectionCode ?? '',
    roadId: section?.roadId ?? roadId ?? 0,
    deoId: section?.deoId ?? 0,
    path: section?.path ?? [],
  })
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [message, setMessage] = useState<string | null>(null)
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    roadsApi.options().then(setRoads)
  }, [])

  // Show the road's other sections in grey, so a new section can start where the last one ends.
  useEffect(() => {
    if (!form.roadId) return setNeighbours([])
    sectionsApi.ofRoad(form.roadId).then((all) => setNeighbours(all.filter((s) => s.id !== section?.id)))
  }, [form.roadId, section?.id])

  // Zoom to the line being edited, or else to the road's other sections. Not to the live line,
  // or the map would jump on every click.
  const fitTo = useMemo(
    () => (section ? section.path : neighbours.flatMap((s) => s.path)),
    [section, neighbours],
  )

  const length = pathLengthM(form.path)
  const selectedRoad = roads.find((r) => r.id === form.roadId)
  const set = <K extends keyof SectionInput>(key: K, value: SectionInput[K]) => setForm((f) => ({ ...f, [key]: value }))

  async function submit(e: FormEvent) {
    e.preventDefault()
    setSaving(true)
    try {
      const saved = section ? await sectionsApi.update(section.id, form) : await sectionsApi.create(form)
      onSaved(saved)
    } catch (err) {
      const apiError = toApiError(err)
      setErrors(apiError.fieldErrors)
      setMessage(apiError.message)
      setSaving(false)
    }
  }

  return (
    <Modal title={section ? `Edit section ${section.sectionCode}` : 'Add road section'} onClose={onCancel} size="xl">
      <form onSubmit={submit} className="grid gap-5 md:grid-cols-[300px_1fr]" noValidate>
        <div className="flex flex-col gap-4">
          <ErrorBanner message={message} />
          <Field label="Road" htmlFor="roadId" error={errors.roadId}>
            <select id="roadId" className="input" value={form.roadId} onChange={(e) => set('roadId', Number(e.target.value))}>
              <option value={0}>Choose…</option>
              {roads.map((r) => (
                <option key={r.id} value={r.id}>
                  {r.roadCode} · {r.name}
                </option>
              ))}
            </select>
          </Field>
          <Field
            label="Section ID"
            htmlFor="sectionCode"
            error={errors.sectionCode}
            hint={selectedRoad ? `e.g. ${selectedRoad.roadCode}-S0${neighbours.length + 1}` : undefined}
          >
            <input
              id="sectionCode"
              className="input uppercase"
              value={form.sectionCode}
              onChange={(e) => set('sectionCode', e.target.value)}
            />
          </Field>
          <Field label="DEO" htmlFor="deoId" error={errors.deoId}>
            <DeoSelect id="deoId" value={form.deoId} deos={lookups?.deos} onChange={(id) => set('deoId', id)} />
          </Field>
          <div className="rounded border border-slate-200 bg-slate-50 p-3">
            <div className="text-xs uppercase tracking-wide text-slate-500">Length</div>
            <div className="text-lg font-semibold tabular-nums">{formatLength(length)}</div>
            <div className="text-xs text-slate-500">
              {form.path.length} point{form.path.length === 1 ? '' : 's'}. The API recalculates this when you save.
            </div>
          </div>
          <div className="mt-auto flex justify-end gap-2">
            <button type="button" className="btn-secondary" onClick={onCancel}>
              Cancel
            </button>
            <button type="submit" className="btn-primary" disabled={saving}>
              {saving ? 'Saving…' : section ? 'Save changes' : 'Add section'}
            </button>
          </div>
        </div>

        <div className="flex min-w-0 flex-col gap-2">
          <div className="flex flex-wrap items-center gap-2 text-sm">
            <span className="text-slate-600">Click the map to add points in order. Green is the start.</span>
            <button type="button" className="btn-secondary ml-auto" disabled={form.path.length === 0} onClick={() => set('path', form.path.slice(0, -1))}>
              Undo last point
            </button>
            <button type="button" className="btn-secondary" disabled={form.path.length === 0} onClick={() => set('path', [])}>
              Clear line
            </button>
          </div>
          <BaseMap heightClass="h-[460px]" fitTo={fitTo} className="map-draw">
            <SectionLines sections={neighbours} />
            <DrawLine path={form.path} onAdd={(p) => set('path', [...form.path, p])} />
          </BaseMap>
          {errors.path && <p className="text-xs text-red-700">{errors.path}</p>}
        </div>
      </form>
    </Modal>
  )
}
