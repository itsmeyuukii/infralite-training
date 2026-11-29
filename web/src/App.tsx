import { useEffect, useState } from 'react'
import { api } from './api/client'

type Health = { status: string; app: string }

export default function App() {
  const [health, setHealth] = useState<Health | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    api
      .get<Health>('/health')
      .then((res) => setHealth(res.data))
      .catch(() => setError('Cannot reach the API. Is `dotnet run` running in api/InfraLite.Api?'))
  }, [])

  return (
    <main className="mx-auto max-w-xl p-8">
      <h1 className="text-2xl font-bold text-brand">InfraLite</h1>
      <p className="mt-2 text-slate-600">Training app for the Web Development course.</p>
      <div className="mt-6 rounded border border-slate-200 bg-white p-4">
        {health && <p className="text-green-700">API status: {health.status}</p>}
        {error && <p className="text-red-700">{error}</p>}
        {!health && !error && <p className="text-slate-500">Checking the API…</p>}
      </div>
    </main>
  )
}
