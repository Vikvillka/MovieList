interface StatusControlProps {
  status: string
  onChange: (status: string) => void
  disabled?: boolean
}

export function StatusControl({ status, onChange, disabled = false }: StatusControlProps) {
  return (
    <div>
      <label htmlFor="library-status">Status</label>{' '}
      <select
        id="library-status"
        value={status}
        disabled={disabled}
        onChange={(event) => onChange(event.target.value)}
      >
        <option value="want_to_watch">Want to Watch</option>
        <option value="watched">Watched</option>
      </select>
    </div>
  )
}
