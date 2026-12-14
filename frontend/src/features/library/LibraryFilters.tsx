import { SORT_OPTIONS, STATUS_OPTIONS } from './libraryOptions'

interface LibraryFiltersProps {
  search: string
  status: string
  sort: string
  onSearchChange: (value: string) => void
  onStatusChange: (value: string) => void
  onSortChange: (value: string) => void
}

export function LibraryFilters({
  search,
  status,
  sort,
  onSearchChange,
  onStatusChange,
  onSortChange,
}: LibraryFiltersProps) {
  return (
    <div>
      <input
        type="search"
        aria-label="Search library"
        placeholder="Search your library"
        value={search}
        onChange={(event) => onSearchChange(event.target.value)}
      />
      <label>
        Status{' '}
        <select value={status} onChange={(event) => onStatusChange(event.target.value)}>
          {STATUS_OPTIONS.map((option) => (
            <option key={option.value} value={option.value}>
              {option.label}
            </option>
          ))}
        </select>
      </label>
      <label>
        Sort{' '}
        <select value={sort} onChange={(event) => onSortChange(event.target.value)}>
          {SORT_OPTIONS.map((option) => (
            <option key={option.value} value={option.value}>
              {option.label}
            </option>
          ))}
        </select>
      </label>
    </div>
  )
}
