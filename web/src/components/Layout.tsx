import { useEffect, useState } from 'react'
import { NavLink, Outlet } from 'react-router-dom'
import { api } from '../api/client'

const links = [
  { to: '/infra', label: 'Infrastructure' },
  { to: '/map', label: 'Map' },
]

export function Layout() {
  const [apiUp, setApiUp] = useState<boolean | null>(null)

  useEffect(() => {
    api
      .get('/health')
      .then(() => setApiUp(true))
      .catch(() => setApiUp(false))
  }, [])

  return (
    <div className="flex min-h-screen flex-col">
      <header className="bg-brand text-white">
        <div className="mx-auto flex max-w-7xl items-center gap-8 px-4 py-3">
          <span className="text-lg font-bold tracking-tight">
            Infra<span className="text-accent">Lite</span>
          </span>
          <nav className="flex gap-1">
            {links.map((l) => (
              <NavLink
                key={l.to}
                to={l.to}
                className={({ isActive }) =>
                  `rounded px-3 py-1.5 text-sm ${isActive ? 'bg-white/15 font-medium' : 'text-white/80 hover:bg-white/10'}`
                }
              >
                {l.label}
              </NavLink>
            ))}
          </nav>
          <span className="ml-auto flex items-center gap-2 text-xs text-white/80">
            <span
              className={`size-2 rounded-full ${apiUp === null ? 'bg-white/40' : apiUp ? 'bg-green-400' : 'bg-red-400'}`}
            />
            {apiUp === null ? 'Checking API' : apiUp ? 'API connected' : 'API offline'}
          </span>
        </div>
      </header>
      <main className="mx-auto w-full max-w-7xl flex-1 px-4 py-6">
        <Outlet />
      </main>
    </div>
  )
}
