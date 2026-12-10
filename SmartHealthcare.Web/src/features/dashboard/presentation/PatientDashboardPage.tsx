import { Link } from '@tanstack/react-router';
import { useAppointments } from '../../appointments/application/useAppointments';
import { useSession } from '../../auth/application/useAuth';
import { QueryState } from '../../../shared/components/QueryState';
export function PatientDashboardPage() {
  const session = useSession(); const query = useAppointments({ page: 1, status: '', fromDateUtc: '', toDateUtc: '' });
  return <><section className="hero"><div><h1>Welcome, {session.data?.fullName}</h1><p>Review your appointments and consultation details.</p></div><Link className="button button-light" to="/appointments/book">Book New Appointment</Link><Link className="button button-light" to="/doctors">Browse Doctors</Link></section><section className="section card"><h2>My Reserved Appointments</h2><QueryState loading={query.isLoading} error={query.error}>{query.data?.items.length ? query.data.items.map(item => <div className="list-item" key={item.id}><strong>Dr. {item.doctorName}</strong><span>{new Date(item.startUtc).toLocaleString()} · {item.status}</span><span>{item.reasonForVisit}</span><Link to="/appointments/$id" params={{ id: item.id }}>View Details</Link></div>) : <p>You don't have any appointments scheduled yet.</p>}{query.data && query.data.totalCount > query.data.items.length && <Link to="/appointments">View all appointments</Link>}</QueryState></section></>;
}
