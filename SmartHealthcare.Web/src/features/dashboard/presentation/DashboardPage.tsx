import { Link } from '@tanstack/react-router';
import { QueryState } from '../../../shared/components/QueryState';
import type { Doctor } from '../../doctors/domain/doctor';
import { formatDoctorName, formatFee } from '../../../shared/format/display';
import { useDashboard } from '../application/useDashboard';
import './dashboard.css';
export function DashboardPage() {
  const query = useDashboard();
  return <>
    <section className="hero home-hero"><div>
      <span className="eyebrow">Modern Clinical Care &amp; Specialists</span>
      <h1>Compassionate Care,<br /><span>Advanced Medicine.</span></h1>
      <p>Connect with board-certified physicians, explore clinical specialties, and schedule your appointment online with ease.</p>
      <div className="home-actions"><Link className="button button-light" to="/doctors">Find a Specialist</Link><Link className="button home-sign-in" to="/login">Patient Sign In</Link></div>
    </div></section>
    <QueryState loading={query.isLoading} error={query.error}>{query.data && <>
      <section className="home-stats" aria-label="Healthcare statistics">
        <article className="home-stat"><strong>{query.data.totalDoctors}+</strong><span>Certified Medical Specialists</span></article>
        <article className="home-stat"><strong>{query.data.totalPatients}+</strong><span>Satisfied Patients Treated</span></article>
      </section>
      <section className="home-specialists">
        <div className="home-specialists-heading"><div><h2>Our Medical Specialists</h2><p>Browse experienced physicians across our departments.</p></div><Link to="/doctors">View All Doctors →</Link></div>
        <div className="home-doctors">{query.data.recentDoctors.length ? query.data.recentDoctors.map(doctor => <HomeDoctorCard key={doctor.id} doctor={doctor} />) : <p>No doctors currently registered.</p>}</div>
      </section>
    </>}</QueryState>
  </>;
}

function HomeDoctorCard({ doctor }: { doctor: Doctor }) {
  return <article className="home-doctor">
    <div className="home-doctor-heading"><span className="home-avatar">{doctor.fullName.charAt(0)}</span><div><h3>{formatDoctorName(doctor.fullName)}</h3><span>{doctor.medicalSpecialty}</span></div></div>
    <div className="home-doctor-footer"><span>Fee: <strong>{formatFee(doctor.consultationFee)}</strong></span><Link to="/doctors/$id" params={{ id: doctor.id }}>View Profile</Link></div>
  </article>;
}
