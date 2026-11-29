import { useEffect, useState } from 'react'

type Props = {
  value: string
  onChange: (value: string) => void
  placeholder?: string
}

/** A search input that waits until typing pauses (300 ms) before searching. */
export function SearchBox({ value, onChange, placeholder = 'Search' }: Props) {
  const [text, setText] = useState(value)

  useEffect(() => {
    if (text === value) return
    const timer = setTimeout(() => onChange(text.trim()), 300)
    return () => clearTimeout(timer)
  }, [text, value, onChange])

  return (
    <input
      type="search"
      className="input w-72 max-w-full"
      placeholder={placeholder}
      value={text}
      onChange={(e) => setText(e.target.value)}
    />
  )
}
