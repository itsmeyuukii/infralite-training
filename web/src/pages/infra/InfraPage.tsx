import { NavLink, Outlet } from 'react-router-dom'

const tabs = [
  { to: 'roads', label: 'Roads' },
  { to: 'sections', label: 'Road Sections' },
  { to: 'bridges', label: 'Bridges' },
]

/** Infrastructure Management: one page with a tab per table, as in MYPS. */
export function InfraPage() {
  return (
    <div className="flex flex-col gap-4">
      <div>
        <h1 className="text-xl font-semibold">Infrastructure Management</h1>
        <p className="text-sm text-slate-500">Roads, their sections and the bridges on them.</p>
      </div>
      <div className="flex gap-1 border-b border-slate-200">
        {tabs.map((t) => (
          <NavLink
            key={t.to}
            to={t.to}
            className={({ isActive }) =>
              `-mb-px border-b-2 px-4 py-2 text-sm ${
                isActive ? 'border-brand font-medium text-brand' : 'border-transparent text-slate-500 hover:text-slate-800'
              }`
            }
          >
            {t.label}
          </NavLink>
        ))}
      </div>
      <Outlet />
    </div>
  )
}
