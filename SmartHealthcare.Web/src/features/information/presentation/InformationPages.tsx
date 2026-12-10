import { Link } from '@tanstack/react-router';
export function PrivacyPage() { return <div className="form-card"><h1>Privacy & Clinical Data Protection</h1><p>SmartHealthcare handles clinical information and patient appointment data. Contact your healthcare provider for details about its data protection and retention policies.</p></div>; }
export function AccessDeniedPage() { return <div className="form-card"><h1>Access denied</h1><p>You do not have permission to view or manage this resource.</p><p><Link to="/">Return to dashboard</Link></p></div>; }
export function LockoutPage() { return <div className="form-card"><h1>Account temporarily locked</h1><p>Please try again later or contact your administrator.</p><p><Link to="/login">Back to login</Link></p></div>; }
export function ErrorPage() { return <div className="form-card" role="alert"><h1>Something went wrong</h1><p>Please try again or return to the dashboard.</p><a href="/">Return to dashboard</a></div>; }
export function NotFoundPage() { return <div className="form-card"><h1>Page not found</h1><Link to="/">Return to dashboard</Link></div>; }
