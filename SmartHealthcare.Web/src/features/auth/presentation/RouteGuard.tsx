import type { ReactNode } from 'react';
import { useSession } from '../application/useAuth';
export function RouteGuard({ children, roles }: { children: ReactNode; roles?: string[] }) {
  const session = useSession();
  if (session.isLoading) return <div className="state" role="status">Checking your session…</div>;
  if (session.error) return <div className="state error" role="alert">Unable to check your session: {session.error.message}</div>;
  if (!session.data) return <div className="state">Please <a href={`/login?returnUrl=${encodeURIComponent(window.location.pathname + window.location.search)}`}>log in</a> to continue.</div>;
  if (roles && !roles.includes(session.data.role)) return <div className="state" role="alert">You do not have access to this page.</div>;
  return children;
}
