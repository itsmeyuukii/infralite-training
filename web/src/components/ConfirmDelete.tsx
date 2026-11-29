import { useState } from 'react'
import { toApiError } from '../api/errors'
import { ErrorBanner } from './Field'
import { Modal } from './Modal'

type Props = {
  title: string
  message: string
  onConfirm: () => Promise<unknown>
  onDone: () => void
  onCancel: () => void
}

/** Asks before deleting, and shows the API's reason if it refuses (e.g. 409). */
export function ConfirmDelete({ title, message, onConfirm, onDone, onCancel }: Props) {
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<string | null>(null)

  async function confirm() {
    setBusy(true)
    setError(null)
    try {
      await onConfirm()
      onDone()
    } catch (e) {
      setError(toApiError(e).message)
      setBusy(false)
    }
  }

  return (
    <Modal title={title} onClose={onCancel}>
      <div className="flex flex-col gap-4">
        <p className="text-sm text-slate-700">{message}</p>
        <ErrorBanner message={error} />
        <div className="flex justify-end gap-2">
          <button className="btn-secondary" onClick={onCancel}>
            Cancel
          </button>
          <button className="btn-danger" onClick={confirm} disabled={busy || error !== null}>
            {busy ? 'Deleting…' : 'Delete'}
          </button>
        </div>
      </div>
    </Modal>
  )
}
