interface StatusControlProps {
  status: string
  onChange: (status: string) => void
  disabled?: boolean
}

const OPTIONS = [
  { value: 'want_to_watch', label: 'Want to Watch' },
  { value: 'watched', label: 'Watched' },
]

export function StatusControl({ status, onChange, disabled = false }: StatusControlProps) {
  return (
    <div className="segmented" role="group" aria-label="Status">
      {OPTIONS.map((option) => (
        <button
          key={option.value}
          type="button"
          className={option.value === status ? 'segmented__item segmented__item--active' : 'segmented__item'}
          aria-pressed={option.value === status}
          disabled={disabled}
          onClick={() => {
            if (option.value !== status) {
              onChange(option.value)
            }
          }}
        >
          {option.label}
        </button>
      ))}
    </div>
  )
}
