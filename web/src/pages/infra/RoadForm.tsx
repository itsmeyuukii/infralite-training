import { useState, type FormEvent } from 'react'
import { toApiError } from '../../api/errors'
import { useLookups } from '../../api/lookups'
import { roadsApi } from '../../api/roads'
import type { Road, RoadInput } from '../../api/types'
import { ErrorBanner, Field } from '../../components/Field'
import { Modal } from '../../components/Modal'

type Props = {
  /** The road to edit, or undefined to add a new one. */
  road?: Road
  onSaved: (road: Road) => void
  onCancel: () => void
}

export function RoadForm({ road, onSaved, onCancel }: Props) {
  const lookups = useLookups()
  const [form, setForm] = useState<RoadInput>({
    roadCode: road?.roadCode ?? '',
    name: road?.name ?? '',
    classificationId: road?.classificationId ?? 0,
  })
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [message, setMessage] = useState<string | null>(null)
  const [saving, setSaving] = useState(false)

  const set = <K extends keyof RoadInput>(key: K, value: RoadInput[K]) => setForm((f) => ({ ...f, [key]: value }))

  // The API does all the checking. The form only shows what the API says.
  async function submit(e: FormEvent) {
    e.preventDefault()
    setSaving(true)
    try {
      const saved = road ? await roadsApi.update(road.id, form) : await roadsApi.create(form)
      onSaved(saved)
    } catch (err) {
      const apiError = toApiError(err)
      setErrors(apiError.fieldErrors)
      setMessage(apiError.message)
      setSaving(false)
    }
  }

  return (
    <Modal title={road ? `Edit road ${road.roadCode}` : 'Add road'} onClose={onCancel}>
      <form onSubmit={submit} className="flex flex-col gap-4" noValidate>
        <ErrorBanner message={message} />
        <Field label="Road ID" htmlFor="roadCode" error={errors.roadCode} hint="e.g. MN-R010. Letters, numbers and dashes.">
          <input
            id="roadCode"
            className="input uppercase"
            value={form.roadCode}
            onChange={(e) => set('roadCode', e.target.value)}
            autoFocus
          />
        </Field>
        <Field label="Road name" htmlFor="name" error={errors.name}>
          <input id="name" className="input" value={form.name} onChange={(e) => set('name', e.target.value)} />
        </Field>
        <Field label="Classification" htmlFor="classificationId" error={errors.classificationId}>
          <select
            id="classificationId"
            className="input"
            value={form.classificationId}
            onChange={(e) => set('classificationId', Number(e.target.value))}
          >
            <option value={0}>Choose…</option>
            {lookups?.classifications.map((c) => (
              <option key={c.id} value={c.id}>
                {c.name}
              </option>
            ))}
          </select>
        </Field>
        <div className="flex justify-end gap-2">
          <button type="button" className="btn-secondary" onClick={onCancel}>
            Cancel
          </button>
          <button type="submit" className="btn-primary" disabled={saving}>
            {saving ? 'Saving…' : road ? 'Save changes' : 'Add road'}
          </button>
        </div>
      </form>
    </Modal>
  )
}
