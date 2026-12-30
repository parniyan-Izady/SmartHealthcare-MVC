import { useEffect, useState } from 'react';
import { Link, useNavigate, useSearch } from '@tanstack/react-router';
import { useSession } from '../../auth/application/useAuth';
import { PageHeader } from '../../../shared/components/PageHeader';
import { Pagination } from '../../../shared/components/Pagination';
import { QueryState } from '../../../shared/components/QueryState';
import { formatDoctorName, formatFee } from '../../../shared/format/display';
import { useDebouncedValue } from '../../../shared/hooks/useDebouncedValue';
import { useDoctors } from '../application/useDoctors';

export function DoctorsPage() {
  const urlSearch = useSearch({ from: '/doctors' });
  const navigate = useNavigate({ from: '/doctors' });

  const [search, setSearch] = useState(urlSearch.search ?? '');
  const [specialty, setSpecialty] = useState(urlSearch.specialty ?? '');
  const page = urlSearch.page ?? 1;

  const debouncedSearch = useDebouncedValue(search, 250);
  const debouncedSpecialty = useDebouncedValue(specialty, 250);

  useEffect(() => {
    const nextSearch = debouncedSearch.trim() || undefined;
    const nextSpecialty = debouncedSpecialty.trim() || undefined;
    if (nextSearch === urlSearch.search && nextSpecialty === urlSearch.specialty) return;
    void navigate({
      search: {
        ...(nextSearch ? { search: nextSearch } : {}),
        ...(nextSpecialty ? { specialty: nextSpecialty } : {}),
      },
      replace: true,
    });
  }, [debouncedSearch, debouncedSpecialty, navigate, urlSearch.search, urlSearch.specialty]);

  const query = useDoctors({
    searchTerm: debouncedSearch,
    page,
    specialty: debouncedSpecialty,
    pageSize: 9,
  });
  const session = useSession();
  const isAdmin = ['Admin', 'SuperAdmin'].includes(session.data?.role ?? '');
  const hasFilters = Boolean(search.trim() || specialty.trim());

  function clearFilters() {
    setSearch('');
    setSpecialty('');
    void navigate({ search: {}, replace: true });
  }

  function setPage(nextPage: number) {
    void navigate({
      search: {
        ...urlSearch,
        ...(nextPage > 1 ? { page: nextPage } : { page: undefined }),
      },
    });
  }

  return (
    <>
      <PageHeader title="Doctors Directory" description="Browse medical specialists and department doctors.">
        {isAdmin && <Link className="button button-primary" to="/doctors/new">+ Register doctor</Link>}
      </PageHeader>
      <div className="filters">
        <label className="search-label">
          Search doctors
          <input value={search} onChange={event => setSearch(event.target.value)} placeholder="Name or license number" />
        </label>
        <label className="search-label">
          Specialty
          <input value={specialty} onChange={event => setSpecialty(event.target.value)} placeholder="e.g. Cardiology" />
        </label>
        {hasFilters && (
          <button type="button" className="button button-dark filters-clear" onClick={clearFilters}>
            Clear filters
          </button>
        )}
      </div>
      <QueryState loading={query.isLoading} error={query.error} onRetry={() => void query.refetch()}>
        <div className="feature-grid">
          {query.data?.items.map(doctor => (
            <article className="card" key={doctor.id}>
              <span className="card-icon" aria-hidden="true">{doctor.fullName.trim().charAt(0).toUpperCase()}</span>
              <h2>{formatDoctorName(doctor.fullName)}</h2>
              <p>
                {doctor.medicalSpecialty}
                <br />
                {doctor.email}
                <br />
                License: {doctor.medicalLicenseNumber}
              </p>
              <strong>Fee: {formatFee(doctor.consultationFee)}</strong>
              <Link to="/doctors/$id" params={{ id: doctor.id }}>View profile →</Link>
            </article>
          ))}
        </div>
        {query.data?.items.length === 0 && <div className="state">No doctors found.</div>}
        {query.data && query.data.totalCount > 0 && <Pagination result={query.data} onPage={setPage} />}
      </QueryState>
    </>
  );
}
