import axios from 'axios'

/** An API failure turned into something a screen can show. */
export type ApiError = {
  /** One sentence for the top of the form or page. */
  message: string
  /** Messages per field, keyed by the JSON field name (roadCode, name, ...). */
  fieldErrors: Record<string, string>
}

type ProblemDetails = { title?: string; detail?: string; errors?: Record<string, string[]> }

/**
 * Reads the ASP.NET error shapes:
 *   400 validation problem  { errors: { roadCode: ["..."] } }
 *   404 / 409 problem       { detail: "..." }
 */
export function toApiError(err: unknown): ApiError {
  if (!axios.isAxiosError(err)) return { message: 'Something went wrong.', fieldErrors: {} }
  if (!err.response) return { message: 'Cannot reach the API. Is it running on port 5080?', fieldErrors: {} }

  const data = err.response.data as ProblemDetails | undefined
  const fieldErrors: Record<string, string> = {}
  for (const [field, messages] of Object.entries(data?.errors ?? {})) {
    const key = field.charAt(0).toLowerCase() + field.slice(1)
    fieldErrors[key] = messages.join(' ')
  }

  const message =
    data?.detail ??
    (Object.keys(fieldErrors).length > 0
      ? 'Check the highlighted fields.'
      : (data?.title ?? `The API answered with status ${err.response.status}.`))

  return { message, fieldErrors }
}
