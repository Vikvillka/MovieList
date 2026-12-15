interface ConfirmDialogProps {
  title: string
  message: string
  confirmLabel: string
  onConfirm: () => void
  onCancel: () => void
  disabled?: boolean
}

export function ConfirmDialog({ title, message, confirmLabel, onConfirm, onCancel, disabled = false }: ConfirmDialogProps) {
  return (
    <div role="alertdialog" aria-modal="true" aria-labelledby="confirm-title" aria-describedby="confirm-message">
      <h2 id="confirm-title">{title}</h2>
      <p id="confirm-message">{message}</p>
      <button type="button" onClick={onConfirm} disabled={disabled}>
        {confirmLabel}
      </button>{' '}
      <button type="button" onClick={onCancel} disabled={disabled}>
        Cancel
      </button>
    </div>
  )
}
