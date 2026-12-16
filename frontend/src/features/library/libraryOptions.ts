export const STATUS_OPTIONS = [
  { value: 'all', label: 'All Movies' },
  { value: 'want_to_watch', label: 'Want to Watch' },
  { value: 'watched', label: 'Watched' },
] as const

export const SORT_OPTIONS = [
  { value: 'added_desc', label: 'Recently added' },
  { value: 'title_asc', label: 'Title A-Z' },
  { value: 'title_desc', label: 'Title Z-A' },
  { value: 'year_desc', label: 'Year (newest first)' },
  { value: 'year_asc', label: 'Year (oldest first)' },
  { value: 'rating_desc', label: 'Personal rating' },
] as const
