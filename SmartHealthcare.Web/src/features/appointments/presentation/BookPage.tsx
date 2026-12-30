import { useState, type FormEvent } from 'react';
import { useQuery } from '@tanstack/react-query';
import { useNavigate } from '@tanstack/react-router';
import { useDoctor, useDoctors } from '../../doctors/application/useDoctors';
import { scheduleRepository } from '../../doctors/infrastructure/scheduleRepository';
import { patientRepository } from '../../patients/infrastructure/patientRepository';
import { formatDoctorName } from '../../../shared/format/display';
import { useDebouncedValue } from '../../../shared/hooks/useDebouncedValue';
import { useBookAppointment } from '../application/useBookAppointment';
import { useSession } from '../../auth/application/useAuth';

export function BookPage() {
  const params = new URLSearchParams(window.location.search);
  const initialDoctor = params.get('doctorId') ?? '';
  const initialPatient = params.get('patientId') ?? '';

  const [doctorId, setDoctorId] = useState(initialDoctor);
  const [patientId, setPatientId] = useState(initialPatient);
  const [patientSearch, setPatientSearch] = useState('');
  const [date, setDate] = useState('');
  const [slot, setSlot] = useState('');
  const [search, setSearch] = useState('');

  const session = useSession();
  const isStaff = Boolean(session.data && session.data.role !== 'Patient');

  const debouncedDoctorSearch = useDebouncedValue(search, 250);
  const debouncedPatientSearch = useDebouncedValue(patientSearch, 250);

  const doctors = useDoctors({ searchTerm: debouncedDoctorSearch, page: 1, specialty: '', pageSize: 100, isActive: true });
  const selectedDoctor = useDoctor(doctorId);
  const patients = useQuery({
    queryKey: ['patients', 'book-picker', debouncedPatientSearch],
    queryFn: ({ signal }) => patientRepository.reports(debouncedPatientSearch, 1, 100, signal),
    enabled: isStaff,
  });
  const booking = useBookAppointment();
  const navigate = useNavigate();

  const choices = doctors.data?.items ?? [];
  const selected = selectedDoctor.data && !choices.some(doctor => doctor.id === selectedDoctor.data?.id) ? selectedDoctor.data : null;
  const patientChoices = patients.data?.items ?? [];

  const available = useQuery({
    queryKey: ['slots', doctorId, date],
    queryFn: () => scheduleRepository.slots(doctorId, date),
    enabled: Boolean(doctorId && date),
  });

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const chosen = available.data?.find(item => item.startTimeUtc === slot);
    if (!chosen) return;
    try {
      await booking.mutateAsync({
        ...(isStaff ? { patientId } : {}),
        doctorId,
        startTimeUtc: chosen.startTimeUtc,
        endTimeUtc: chosen.endTimeUtc,
        reasonForVisit: String(form.get('reasonForVisit') ?? ''),
      });
      await navigate({ to: '/appointments' });
    } catch {
      return;
    }
  }

  const combinedError = booking.error || doctors.error || available.error || selectedDoctor.error || patients.error;

  return (
    <div className="form-card">
      <h1>Book an appointment</h1>
      <p>Choose a doctor, date, and available time. Times are shown in clinic local time (Asia/Tehran).</p>
      <form onSubmit={submit}>
        {isStaff && (
          <>
            <label>
              Search patients
              <input
                value={patientSearch}
                onChange={event => setPatientSearch(event.target.value)}
                placeholder="Name, national code, or phone"
              />
            </label>
            <label>
              Patient
              <select
                value={patientId}
                onChange={event => setPatientId(event.target.value)}
                required
                disabled={patients.isLoading}
              >
                <option value="">Select a patient</option>
                {patientChoices.map(patient => (
                  <option key={patient.patientId} value={patient.patientId}>
                    {patient.fullName} — {patient.nationalCode}
                  </option>
                ))}
              </select>
            </label>
            {patients.data && patients.data.totalCount > patientChoices.length && (
              <p>Showing the first 100 matching patients. Search by name or national code to narrow the results.</p>
            )}
          </>
        )}
        <label>
          Search doctors
          <input value={search} onChange={event => setSearch(event.target.value)} placeholder="Name or license" />
        </label>
        <label>
          Doctor
          <select value={doctorId} onChange={event => { setDoctorId(event.target.value); setSlot(''); }} required>
            <option value="">Select a doctor</option>
            {selected && (
              <option value={selected.id}>
                {formatDoctorName(selected.fullName)} — {selected.medicalSpecialty}
              </option>
            )}
            {choices.map(doctor => (
              <option key={doctor.id} value={doctor.id}>
                {formatDoctorName(doctor.fullName)} — {doctor.medicalSpecialty}
              </option>
            ))}
          </select>
        </label>
        {doctors.data && doctors.data.totalCount > choices.length && (
          <p>Showing the first 100 matches. Search by name or license to narrow the results.</p>
        )}
        <label>
          Date
          <input type="date" value={date} onChange={event => { setDate(event.target.value); setSlot(''); }} required />
        </label>
        <label>
          Available time
          <select value={slot} onChange={event => setSlot(event.target.value)} required disabled={!doctorId || !date || available.isLoading}>
            <option value="">Select a time</option>
            {available.data?.map(item => (
              <option key={item.startTimeUtc} value={item.startTimeUtc}>{item.label}</option>
            ))}
          </select>
        </label>
        {doctorId && date && available.data?.length === 0 && <p>No available times for this date.</p>}
        <label>
          Reason for visit
          <textarea name="reasonForVisit" maxLength={500} placeholder="Optional note for the doctor" />
        </label>
        {combinedError && <div role="alert" className="error">{combinedError.message}</div>}
        <button
          className="button button-primary"
          disabled={booking.isPending || doctors.isLoading || (isStaff && patients.isLoading) || !!doctors.error || !!selectedDoctor.error || !!patients.error}
        >
          Book appointment
        </button>
      </form>
    </div>
  );
}
