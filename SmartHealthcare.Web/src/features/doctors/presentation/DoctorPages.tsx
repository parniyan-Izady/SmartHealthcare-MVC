import { useState, type FormEvent } from 'react';
import { Link, useNavigate, useParams } from '@tanstack/react-router';
import { useSession } from '../../auth/application/useAuth';
import { ConfirmDialog } from '../../../shared/components/ConfirmDialog';
import { Field } from '../../../shared/components/Field';
import { QueryState } from '../../../shared/components/QueryState';
import { formatDoctorName, formatFee } from '../../../shared/format/display';
import type { Doctor, DoctorCreate, DoctorUpdate } from '../domain/doctor';
import { useDoctor, useDeleteDoctor, useSaveDoctor } from '../application/useDoctors';

export function DoctorDetailsPage() {
  const { id = '' } = useParams({ strict: false });
  const [confirmOpen, setConfirmOpen] = useState(false);
  const query = useDoctor(id);
  const session = useSession();
  const write = useDeleteDoctor();
  const navigate = useNavigate();
  const isAdmin = ['Admin', 'SuperAdmin'].includes(session.data?.role ?? '');
  const canEdit = isAdmin || (session.data?.role === 'Doctor' && query.data?.userId === session.data.userId);
  async function confirmRemove() {
    try {
      await write.mutateAsync(id);
      setConfirmOpen(false);
      await navigate({ to: '/doctors' });
    } catch {
      setConfirmOpen(false);
    }
  }
  const loginReturnUrl = `/appointments/book?doctorId=${encodeURIComponent(id)}`;
  return (
    <QueryState loading={query.isLoading} error={query.error} onRetry={() => void query.refetch()}>
      {query.data && (
        <div className="form-card">
          <Link className="back-link" to="/doctors">← Back to Doctors</Link>
          <h1>{formatDoctorName(query.data.fullName)}</h1>
          <p>{query.data.medicalSpecialty}</p>
          <dl className="details">
            <dt>Email</dt><dd>{query.data.email}</dd>
            <dt>License</dt><dd>{query.data.medicalLicenseNumber}</dd>
            <dt>Consultation fee</dt><dd>{formatFee(query.data.consultationFee)}</dd>
            <dt>Office</dt><dd>{query.data.officeAddress}</dd>
            <dt>Status</dt><dd>{query.data.isActive ? 'Active' : 'Inactive'}</dd>
          </dl>
          <div className="actions">
            {canEdit && (
              <>
                <Link className="button button-primary" to="/doctors/$id/edit" params={{ id }}>Edit</Link>
                <Link className="button button-dark" to="/doctors/$id/schedule" params={{ id }}>Manage schedule</Link>
              </>
            )}
            {['Patient', 'Receptionist', 'Admin', 'SuperAdmin'].includes(session.data?.role ?? '') && (
              <Link className="button button-primary" to="/appointments/book" search={{ doctorId: id }}>Book appointment</Link>
            )}
            {!session.data && (
              <Link className="button button-primary" to="/login" search={{ returnUrl: loginReturnUrl }}>Log in to book appointment</Link>
            )}
            {isAdmin && (
              <button className="button button-danger" onClick={() => setConfirmOpen(true)} disabled={write.isPending}>Delete</button>
            )}
          </div>
          {write.error && <p className="error" role="alert">{write.error.message}</p>}
          <ConfirmDialog
            open={confirmOpen}
            title="Delete doctor"
            message={`Are you sure you want to delete ${formatDoctorName(query.data.fullName)}?`}
            confirmLabel="Confirm delete"
            pending={write.isPending}
            onConfirm={() => void confirmRemove()}
            onCancel={() => setConfirmOpen(false)}
          />
        </div>
      )}
    </QueryState>
  );
}

function DoctorForm({ doctor }: { doctor?: Doctor }) {
  const write = useSaveDoctor(); const navigate = useNavigate();
  async function submit(event: FormEvent<HTMLFormElement>) { event.preventDefault(); const values = Object.fromEntries(new FormData(event.currentTarget).entries()); const common: DoctorUpdate = { firstName: String(values.firstName), lastName: String(values.lastName), medicalSpecialty: String(values.medicalSpecialty), consultationFee: Number(values.consultationFee), officeAddress: String(values.officeAddress) }; const input: DoctorCreate = { ...common, email: String(values.email), password: String(values.password), phoneNumber: String(values.phoneNumber), medicalLicenseNumber: String(values.medicalLicenseNumber) }; try { await write.mutateAsync(doctor ? { kind: 'update', id: doctor.id, input: common } : { kind: 'create', input }); await navigate({ to: '/doctors' }); } catch { return; } }
  return <div className="form-card"><h1>{doctor ? 'Edit doctor' : 'Register doctor'}</h1><form onSubmit={submit}><Field label="First name" name="firstName" defaultValue={doctor?.firstName} required maxLength={50} /><Field label="Last name" name="lastName" defaultValue={doctor?.lastName} required maxLength={50} />{!doctor && <><Field label="Email" name="email" type="email" required /><Field label="Password" name="password" type="password" minLength={6} required /><Field label="Phone number" name="phoneNumber" type="tel" required /><Field label="Medical license number" name="medicalLicenseNumber" required maxLength={50} /></>}<Field label="Specialty" name="medicalSpecialty" defaultValue={doctor?.medicalSpecialty} required maxLength={100} /><Field label="Consultation fee" name="consultationFee" type="number" min="0" max="1000000" step="0.01" defaultValue={doctor?.consultationFee} required /><Field label="Office address" name="officeAddress" defaultValue={doctor?.officeAddress} required maxLength={250} />{write.error && <div className="error" role="alert">{write.error.message}</div>}<button className="button button-primary" disabled={write.isPending}>Save</button></form></div>;
}
export function DoctorCreatePage() { return <DoctorForm />; }
export function DoctorEditPage() { const { id = '' } = useParams({ strict: false }); const query = useDoctor(id); const session = useSession(); const allowed = session.data && (['Admin', 'SuperAdmin'].includes(session.data.role) || (session.data.role === 'Doctor' && query.data?.userId === session.data.userId)); return <QueryState loading={query.isLoading || session.isLoading} error={query.error ?? session.error}>{query.data && (allowed ? <DoctorForm doctor={query.data} /> : <div className="state" role="alert">You do not have access to this profile.</div>)}</QueryState>; }
