import type { ReactNode } from 'react';
export function QueryState({ loading, error, children }: { loading: boolean; error: Error | null; children: ReactNode }) {
  if (loading) return <div className="state" role="status">Loading…</div>;
  if (error) return <div className="state error" role="alert">Unable to load data: {error.message}</div>;
  return children;
}
