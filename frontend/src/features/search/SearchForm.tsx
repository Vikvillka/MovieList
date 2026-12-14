import { useState, type FormEvent } from 'react'

interface SearchFormProps {
  onSearch: (query: string) => void
  disabled?: boolean
}

const MAX_QUERY_LENGTH = 200

export function SearchForm({ onSearch, disabled = false }: SearchFormProps) {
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
    <form role="search" onSubmit={handleSubmit}>
      <label htmlFor="movie-title">Movie title</label>{' '}
      <input
        id="movie-title"
        type="text"
        value={value}
        maxLength={MAX_QUERY_LENGTH}
        onChange={(event) => setValue(event.target.value)}
      />{' '}
      <button type="submit" disabled={disabled}>
        Search
      </button>
      {validationError && <p role="alert">{validationError}</p>}
    </form>
  )
}
