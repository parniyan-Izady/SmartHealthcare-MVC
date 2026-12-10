import { useState } from 'react';
import { Link } from '@tanstack/react-router';
import { useSession } from '../../auth/application/useAuth';
import { DataTable } from '../../../shared/components/DataTable';
import { PageHeader } from '../../../shared/components/PageHeader';
import { QueryState } from '../../../shared/components/QueryState';
import { Pagination } from '../../../shared/components/Pagination';
import { usePatients } from '../application/usePatients';
export function PatientsPage() {
  const [search, setSearch] = useState(''); const [page, setPage] = useState(1); const query = usePatients(search, page); const session = useSession(); const canBook = ['SuperAdmin', 'Admin', 'Receptionist'].includes(session.data?.role ?? '');
  return <><PageHeader title="Patient Reports" description="Review patient appointment information.">{canBook && <Link className="button button-primary" to="/patients/new">+ Register patient</Link>}</PageHeader><label className="search-label">Search patients<input value={search} onChange={event => { setSearch(event.target.value); setPage(1); }} /></label><QueryState loading={query.isLoading} error={query.error}><DataTable items={query.data?.items ?? []} keyOf={item => item.patientId} columns={[{ title: 'Patient', render: item => item.fullName }, { title: 'National code', render: item => item.nationalCode }, { title: 'Phone', render: item => item.phoneNumber }, { title: 'Appointments', render: item => item.totalAppointmentsCount }, { title: 'Last appointment', render: item => item.lastAppointmentDateUtc ? new Date(item.lastAppointmentDateUtc).toLocaleDateString() : '—' }, { title: 'Actions', render: item => canBook ? <a href={`/appointments/book?patientId=${encodeURIComponent(item.patientId)}`}>Book visit</a> : null }]} />{query.data && <Pagination result={query.data} onPage={setPage} />}</QueryState></>;
}
