import { useState } from 'react';
import { Link } from '@tanstack/react-router';
import { useSession } from '../../auth/application/useAuth';
import { PageHeader } from '../../../shared/components/PageHeader';
import { Pagination } from '../../../shared/components/Pagination';
import { QueryState } from '../../../shared/components/QueryState';
import { useDoctors } from '../application/useDoctors';
export function DoctorsPage() {
  const [search, setSearch] = useState(''); const [specialty, setSpecialty] = useState(''); const [page, setPage] = useState(1); const query = useDoctors({ searchTerm: search, page, specialty, pageSize: 10 }); const session = useSession();
  const isAdmin = ['Admin', 'SuperAdmin'].includes(session.data?.role ?? '');
  return <><PageHeader title="Doctors Directory" description="Browse medical specialists and department doctors.">{isAdmin && <Link className="button button-primary" to="/doctors/new">+ Register doctor</Link>}</PageHeader><div className="filters"><label className="search-label">Search doctors<input value={search} onChange={event => { setSearch(event.target.value); setPage(1); }} placeholder="Name or license" /></label><label className="search-label">Specialty<input value={specialty} onChange={event => { setSpecialty(event.target.value); setPage(1); }} placeholder="Specialty" /></label></div><QueryState loading={query.isLoading} error={query.error}><div className="feature-grid">{query.data?.items.map(doctor => <article className="card" key={doctor.id}><span className="card-icon">✚</span><h2>{doctor.fullName}</h2><p>{doctor.medicalSpecialty}<br />{doctor.email}<br />License: {doctor.medicalLicenseNumber}</p><strong>${doctor.consultationFee}</strong><Link to="/doctors/$id" params={{ id: doctor.id }}>View profile →</Link></article>)}</div>{query.data?.items.length === 0 && <div className="state">No doctors found.</div>}{query.data && <Pagination result={query.data} onPage={setPage} />}</QueryState></>;
}
