import { SORT_OPTIONS, STATUS_OPTIONS } from './libraryOptions'
import './Library.css'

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
    <div className="library-filters">
      <input
        type="search"
        aria-label="Search library"
        placeholder="Search in your collection..."
        value={search}
        onChange={(event) => onSearchChange(event.target.value)}
      />
      <div className="library-filters__chips">
        {STATUS_OPTIONS.map((option) => (
          <button
            key={option.value}
            type="button"
            className={option.value === status ? 'chip chip--active' : 'chip'}
            aria-pressed={option.value === status}
            onClick={() => onStatusChange(option.value)}
          >
            {option.label}
          </button>
        ))}
      </div>
      <select aria-label="Sort" value={sort} onChange={(event) => onSortChange(event.target.value)}>
        {SORT_OPTIONS.map((option) => (
          <option key={option.value} value={option.value}>
            {option.label}
          </option>
        ))}
      </select>
    </div>
  )
}
