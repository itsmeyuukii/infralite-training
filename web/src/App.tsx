import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import { Layout } from './components/Layout'
import { BridgesTab } from './pages/infra/BridgesTab'
import { InfraPage } from './pages/infra/InfraPage'
import { RoadsTab } from './pages/infra/RoadsTab'
import { SectionsTab } from './pages/infra/SectionsTab'
import { MapPage } from './pages/map/MapPage'

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route index element={<Navigate to="/infra/roads" replace />} />
          <Route path="infra" element={<InfraPage />}>
            <Route index element={<Navigate to="roads" replace />} />
            <Route path="roads" element={<RoadsTab />} />
            <Route path="sections" element={<SectionsTab />} />
            <Route path="bridges" element={<BridgesTab />} />
          </Route>
          <Route path="map" element={<MapPage />} />
          <Route path="*" element={<p className="text-slate-500">Page not found.</p>} />
        </Route>
      </Routes>
    </BrowserRouter>
  )
}
