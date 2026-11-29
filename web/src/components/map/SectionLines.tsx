import { Polyline, Tooltip } from 'react-leaflet'
import type { Section } from '../../api/types'
import { toTuple } from '../../utils/geo'

type Props = {
  sections: Section[]
  color?: string
  dashed?: boolean
}

/** Draws road sections as lines, with the Section ID shown on hover. */
export function SectionLines({ sections, color = '#64748b', dashed = true }: Props) {
  return (
    <>
      {sections.map((s) => (
        <Polyline
          key={s.id}
          positions={s.path.map(toTuple)}
          pathOptions={{ color, weight: 4, opacity: 0.8, dashArray: dashed ? '6 6' : undefined }}
        >
          <Tooltip sticky>{s.sectionCode}</Tooltip>
        </Polyline>
      ))}
    </>
  )
}
