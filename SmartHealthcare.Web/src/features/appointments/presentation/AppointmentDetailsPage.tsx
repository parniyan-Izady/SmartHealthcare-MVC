import { useState, type FormEvent } from 'react';
import { useParams } from '@tanstack/react-router';
import { useSession } from '../../auth/application/useAuth';
import { QueryState } from '../../../shared/components/QueryState';
import { useAppointment, useAppointmentAction } from '../application/useAppointments';
export function AppointmentDetailsPage() {
  const { id = '' } = useParams({ strict: false }); const query = useAppointment(id); const session = useSession(); const write = useAppointmentAction(id); const [reason, setReason] = useState('');
  const role = session.data?.role ?? ''; const canComplete = ['SuperAdmin', 'Admin', 'Doctor', 'Receptionist'].includes(role);
  async function act(action: 'cancel' | 'complete' | 'no-show', reason?: string) { try { await write.mutateAsync({ action, reason }); setReason(''); } catch { return; } }
  function cancel(event: FormEvent) { event.preventDefault(); if (reason.trim()) void act('cancel', reason.trim()); }
  return <QueryState loading={query.isLoading} error={query.error}>{query.data && <div className="form-card"><h1>Appointment details</h1><dl className="details"><dt>Patient</dt><dd>{query.data.patientName}</dd><dt>Doctor</dt><dd>{query.data.doctorName}</dd><dt>Start</dt><dd>{new Date(query.data.startUtc).toLocaleString()}</dd><dt>End</dt><dd>{new Date(query.data.endUtc).toLocaleString()}</dd><dt>Status</dt><dd>{query.data.status}</dd><dt>Reason</dt><dd>{query.data.reasonForVisit || '—'}</dd><dt>Cancellation reason</dt><dd>{query.data.cancellationReason || '—'}</dd></dl>{query.data.status === 'Scheduled' && <>{canComplete && <div className="actions"><button className="button button-primary" disabled={write.isPending} onClick={() => void act('complete')}>Mark completed</button><button className="button button-dark" disabled={write.isPending} onClick={() => void act('no-show')}>Mark no-show</button></div>}{session.data && <form onSubmit={cancel}><label>Cancellation reason<input value={reason} onChange={event => setReason(event.target.value)} required maxLength={500} /></label><button className="button button-danger" disabled={write.isPending}>Cancel appointment</button></form>}</>}{write.error && <p className="error" role="alert">{write.error.message}</p>}</div>}</QueryState>;
}
