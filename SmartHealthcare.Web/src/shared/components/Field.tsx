import { useId, useState, type InputHTMLAttributes } from 'react';

export function Field({
  label,
  hint,
  required,
  id,
  type,
  ...props
}: InputHTMLAttributes<HTMLInputElement> & { label: string; hint?: string }) {
  const generatedId = useId();
  const inputId = id ?? generatedId;
  const hintId = hint ? `${inputId}-hint` : undefined;
  const isPassword = type === 'password';
  const [revealed, setRevealed] = useState(false);

  return (
    <div className="field-group">
      <label htmlFor={inputId} className={required ? 'field-required' : undefined}>{label}</label>
      <div className={isPassword ? 'password-input-wrap' : undefined}>
        <input
          id={inputId}
          type={isPassword && revealed ? 'text' : type}
          required={required}
          aria-describedby={hintId}
          {...props}
        />
        {isPassword && (
          <button
            type="button"
            className="password-toggle"
            aria-label={revealed ? `Hide ${label}` : `Show ${label}`}
            onClick={() => setRevealed(value => !value)}
          >
            {revealed ? 'Hide' : 'Show'}
          </button>
        )}
      </div>
      {hint && <span id={hintId} className="field-hint">{hint}</span>}
    </div>
  );
}
