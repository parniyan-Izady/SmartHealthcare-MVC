import type { ReactNode } from 'react';

export function QueryState({
  loading,
  error,
  onRetry,
  children,
}: {
  loading: boolean;
  error: Error | null;
  onRetry?: () => void;
  children: ReactNode;
}) {
  if (loading) return <div className="state" role="status">Loading…</div>;
  if (error) {
    return (
      <div className="state error" role="alert">
        <span>Unable to load data: {error.message}</span>
        {onRetry && (
          <button type="button" className="button button-dark" style={{ marginLeft: 12 }} onClick={onRetry}>
            Retry
          </button>
        )}
      </div>
    );
  }
  return children;
}
