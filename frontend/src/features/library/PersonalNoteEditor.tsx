import { useState } from 'react'

interface PersonalNoteEditorProps {
  note: string | null
  saving: boolean
  onSave: (note: string | null) => void
}

export function PersonalNoteEditor({ note, saving, onSave }: PersonalNoteEditorProps) {
  // Draft is null until the user types, so the field follows the saved note by default.
  const [draft, setDraft] = useState<string | null>(null)
  const text = draft ?? note ?? ''

  return (
    <div>
      <label htmlFor="personal-note">Personal note</label>
      <br />
      <textarea id="personal-note" value={text} rows={3} onChange={(event) => setDraft(event.target.value)} />
      <br />
      <button
        type="button"
        disabled={saving}
        onClick={() => {
          setDraft(null)
          onSave(text.trim() === '' ? null : text)
        }}
      >
        Save note
      </button>
    </div>
  )
}
