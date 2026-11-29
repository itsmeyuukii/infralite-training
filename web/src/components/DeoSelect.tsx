import type { DeoOption } from '../api/types'

type Props = {
  id: string
  value: number
  deos: DeoOption[] | undefined
  onChange: (deoId: number) => void
}

/** DEOs grouped by region. */
export function DeoSelect({ id, value, deos, onChange }: Props) {
  const regions = [...new Set((deos ?? []).map((d) => d.regionName))]
  return (
    <select id={id} className="input" value={value} onChange={(e) => onChange(Number(e.target.value))}>
      <option value={0}>Choose…</option>
      {regions.map((region) => (
        <optgroup key={region} label={region}>
          {deos!
            .filter((d) => d.regionName === region)
            .map((d) => (
              <option key={d.id} value={d.id}>
                {d.name}
              </option>
            ))}
        </optgroup>
      ))}
    </select>
  )
}
