import { useState, type FormEvent } from 'react'
import { SearchIcon } from '../../shared/icons'
import './Search.css'

interface SearchFormProps {
  onSearch: (query: string) => void
  onClear?: () => void
  disabled?: boolean
}

const MAX_QUERY_LENGTH = 200

export function SearchForm({ onSearch, onClear, disabled = false }: SearchFormProps) {
  const [value, setValue] = useState('')
  const [validationError, setValidationError] = useState<string | null>(null)

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const query = value.trim()
    if (query.length === 0) {
      setValidationError('Enter a movie title to search.')
      return
    }

    setValidationError(null)
    onSearch(query)
  }

  return (
    <form role="search" className="search-form" onSubmit={handleSubmit}>
      <div className="search-form__row">
        <label htmlFor="movie-title" className="visually-hidden">
          Movie title
        </label>
        <span className="search-form__icon">
          <SearchIcon />
        </span>
        <input
          id="movie-title"
          type="text"
          placeholder="Search for a movie..."
          value={value}
          maxLength={MAX_QUERY_LENGTH}
          onChange={(event) => {
            setValue(event.target.value)
            if (event.target.value === '') {
              onClear?.()
            }
          }}
        />
        <button type="submit" disabled={disabled}>
          Search
        </button>
      </div>
      {validationError && <p role="alert">{validationError}</p>}
    </form>
  )
}
