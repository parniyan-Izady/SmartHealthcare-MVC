import { useState } from 'react';
import { Link } from '@tanstack/react-router';
import { useSession } from '../../auth/application/useAuth';
import { DataTable } from '../../../shared/components/DataTable';
import { PageHeader } from '../../../shared/components/PageHeader';
import { QueryState } from '../../../shared/components/QueryState';
import { Pagination } from '../../../shared/components/Pagination';
import { useAppointments } from '../application/useAppointments';
export function AppointmentsPage() {
  const [page, setPage] = useState(1); const [status, setStatus] = useState(''); const [fromDateUtc, setFromDateUtc] = useState(''); const [toDateUtc, setToDateUtc] = useState(''); const query = useAppointments({ page, status, fromDateUtc, toDateUtc }); const session = useSession(); const canBook = ['SuperAdmin', 'Admin', 'Patient', 'Receptionist'].includes(session.data?.role ?? '');
  return <><PageHeader title="Appointments" description="View and manage appointments.">{canBook && <Link className="button button-primary" to="/appointments/book">+ Book appointment</Link>}</PageHeader><label className="search-label">Status<select value={status} onChange={event => { setStatus(event.target.value); setPage(1); }}><option value="">All statuses</option><option>Scheduled</option><option>Completed</option><option>Cancelled</option><option>NoShow</option></select></label><div className="filters"><label className="search-label">From date (UTC)<input type="date" value={fromDateUtc} onChange={event => { setFromDateUtc(event.target.value); setPage(1); }} /></label><label className="search-label">To date (UTC)<input type="date" value={toDateUtc} onChange={event => { setToDateUtc(event.target.value); setPage(1); }} /></label></div><QueryState loading={query.isLoading} error={query.error}><DataTable items={query.data?.items ?? []} keyOf={item => item.id} columns={[{ title: 'Patient', render: item => item.patientName }, { title: 'Doctor', render: item => item.doctorName }, { title: 'Start', render: item => new Date(item.startUtc).toLocaleString() }, { title: 'Status', render: item => item.status }, { title: 'Details', render: item => <Link to="/appointments/$id" params={{ id: item.id }}>View</Link> }]} />{query.data && <Pagination result={query.data} onPage={setPage} />}</QueryState></>;
}
