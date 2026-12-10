import { ApiError } from '../shared/api/errors';
import type { Doctor } from '../features/doctors/domain/doctor';
import type { Appointment } from '../features/appointments/domain/appointment';
import type { Staff } from '../features/staff/domain/staff';

type User = { id: string; firstName: string; lastName: string; email: string; password: string; phoneNumber: string; role: string; isActive: boolean; failedLogins?: number; lockedUntil?: number; nationalCode?: string; dateOfBirth?: string; gender?: string; bloodGroup?: string; medicalInsuranceNumber?: string };
type Schedule = { dayOfWeek: number; startTime: string; endTime: string; slotDurationMinutes: number };
type Store = { users: User[]; doctors: Doctor[]; appointments: Appointment[]; staff: Staff[]; schedules: Record<string, Schedule[]>; session: string | null };
const key = 'smarthealthcare.mock.v1';
const password = 'Demo123!';
const names = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
const id = () => crypto.randomUUID();
const seed = (): Store => {
  const users: User[] = [
    { id: 'admin', firstName: 'Alex', lastName: 'Admin', email: 'admin@demo.local', password, phoneNumber: '5550101', role: 'SuperAdmin', isActive: true },
    { id: 'receptionist', firstName: 'Riley', lastName: 'Receptionist', email: 'receptionist@demo.local', password, phoneNumber: '5550102', role: 'Receptionist', isActive: true },
    { id: 'doctor-user', firstName: 'Sara', lastName: 'Morgan', email: 'doctor@demo.local', password, phoneNumber: '5550103', role: 'Doctor', isActive: true },
    { id: 'patient', firstName: 'Taylor', lastName: 'Patient', email: 'patient@demo.local', password, phoneNumber: '5550104', role: 'Patient', isActive: true, nationalCode: '1234567890' },
  ];
  const doctor: Doctor = { id: 'doctor-1', userId: 'doctor-user', firstName: 'Sara', lastName: 'Morgan', fullName: 'Sara Morgan', email: 'doctor@demo.local', medicalSpecialty: 'Cardiology', medicalLicenseNumber: 'MED-1001', consultationFee: 100, officeAddress: 'Main clinic, room 101', isActive: true };
  const start = new Date(); start.setUTCDate(start.getUTCDate() + 2); start.setUTCHours(10, 0, 0, 0);
  const end = new Date(start.getTime() + 30 * 60000);
  return { users, doctors: [doctor], appointments: [{ id: 'appointment-1', patientId: 'patient', patientName: 'Taylor Patient', doctorId: doctor.id, doctorName: doctor.fullName, startUtc: start.toISOString(), endUtc: end.toISOString(), status: 'Scheduled', reasonForVisit: 'Consultation', cancellationReason: null }], staff: [{ id: 'receptionist', email: users[1].email, phoneNumber: users[1].phoneNumber, role: 'Receptionist', isActive: true, createdAtUtc: new Date().toISOString() }], schedules: { [doctor.id]: names.map((_, dayOfWeek) => ({ dayOfWeek, startTime: '09:00', endTime: '17:00', slotDurationMinutes: 30 })) }, session: null };
};
const load = (): Store => { try { const value = localStorage.getItem(key); return value ? JSON.parse(value) as Store : seed(); } catch { return seed(); } };
const save = (store: Store) => localStorage.setItem(key, JSON.stringify(store));
const fail = (message: string, status = 400): never => { throw new ApiError(message, status); };
const page = <T,>(items: T[], params: URLSearchParams) => { const current = Math.max(1, Number(params.get('page')) || 1); const pageSize = Math.max(1, Number(params.get('pageSize')) || 10); return { items: items.slice((current - 1) * pageSize, current * pageSize), totalCount: items.length, page: current, pageSize }; };
const session = (user: User) => ({ userId: user.id, fullName: `${user.firstName} ${user.lastName}`.trim(), email: user.email, role: user.role });
const minutes = (time: string) => { const [hours, mins] = time.split(':').map(Number); return hours * 60 + mins; };
const slots = (store: Store, doctorId: string, date: string) => {
  const day = new Date(`${date}T00:00:00Z`); if (Number.isNaN(day.getTime())) return [];
  const schedule = store.schedules[doctorId]?.find(item => item.dayOfWeek === day.getUTCDay()); if (!schedule) return [];
  const result: { startTimeUtc: string; endTimeUtc: string; label: string }[] = [];
  for (let time = minutes(schedule.startTime); time + schedule.slotDurationMinutes <= minutes(schedule.endTime); time += schedule.slotDurationMinutes) {
    const start = new Date(day); start.setUTCHours(0, time, 0, 0); const end = new Date(start.getTime() + schedule.slotDurationMinutes * 60000);
    if (start <= new Date() || store.appointments.some(item => item.doctorId === doctorId && item.status !== 'Cancelled' && new Date(item.startUtc) < end && new Date(item.endUtc) > start)) continue;
    result.push({ startTimeUtc: start.toISOString(), endTimeUtc: end.toISOString(), label: `${start.toISOString().slice(11, 16)} – ${end.toISOString().slice(11, 16)} UTC` });
  }
  return result;
};

export async function mockRequest<T>(path: string, options: RequestInit = {}): Promise<T> {
  const store = load(); const url = new URL(path, 'http://mock.local'); const parts = url.pathname.split('/').filter(Boolean); const method = options.method ?? 'GET';
  const body: Record<string, any> = typeof options.body === 'string' ? JSON.parse(options.body) : {};
  const user = store.users.find(item => item.id === store.session && item.isActive);
  const requireUser = () => user ?? fail('Please log in.', 401);
  const requireRole = (...roles: string[]) => { const current = requireUser(); if (!roles.includes(current.role)) fail('Access denied.', 403); return current; };
  const admin = () => requireRole('Admin', 'SuperAdmin');
  const done = (value?: unknown) => { save(store); return structuredClone(value) as T; };
  const resource = parts[0]; const resourceId = parts[1]; const action = parts[2];
  if (resource === 'auth') {
    if (resourceId === 'me') return done(session(requireUser()));
    if (resourceId === 'logout') { store.session = null; return done(); }
    if (resourceId === 'login') { const found = store.users.find(item => item.email.toLowerCase() === String(body.email).toLowerCase() && item.isActive); if (found?.lockedUntil && found.lockedUntil > Date.now()) fail('Account temporarily locked.', 423); if (!found || found.password !== body.password) { if (found) { found.failedLogins = (found.failedLogins ?? 0) + 1; if (found.failedLogins >= 5) { found.failedLogins = 0; found.lockedUntil = Date.now() + 5 * 60000; save(store); fail('Account temporarily locked.', 423); } save(store); } fail('Invalid email or password.', 401); } found!.failedLogins = 0; found!.lockedUntil = undefined; store.session = found!.id; return done(session(found!)); }
    if (resourceId === 'register') { if (store.users.some(item => item.email.toLowerCase() === String(body.email).toLowerCase())) fail('Email already exists.'); if (store.users.some(item => item.nationalCode === body.nationalCode)) fail('National code already exists.'); const created: User = { id: id(), firstName: body.firstName, lastName: body.lastName, email: body.email, password: body.password, phoneNumber: body.phoneNumber, nationalCode: body.nationalCode, dateOfBirth: body.dateOfBirth, gender: body.gender, role: 'Patient', isActive: true }; store.users.push(created); store.session = created.id; return done(session(created)); }
  }
  if (resource === 'profile') {
    const current = requireUser(); const doctor = store.doctors.find(item => item.userId === current.id);
    if (method === 'GET') return done({ ...current, password: undefined, medicalSpecialty: doctor?.medicalSpecialty ?? '', consultationFee: doctor?.consultationFee ?? 0, officeAddress: doctor?.officeAddress ?? '' });
    if (method === 'PUT') { Object.assign(current, { firstName: body.firstName, lastName: body.lastName, phoneNumber: body.phoneNumber }); if (doctor) Object.assign(doctor, { firstName: body.firstName, lastName: body.lastName, fullName: `${body.firstName} ${body.lastName}`, medicalSpecialty: body.medicalSpecialty, consultationFee: body.consultationFee, officeAddress: body.officeAddress }); return done(session(current)); }
  }
  if (resource === 'dashboard') { const visible = user?.role === 'Patient' ? store.appointments.filter(item => item.patientId === user.id) : user?.role === 'Doctor' ? store.appointments.filter(item => store.doctors.some(doctor => doctor.id === item.doctorId && doctor.userId === user.id)) : store.appointments; return done({ totalDoctors: store.doctors.filter(item => item.isActive).length, totalAppointments: visible.length, totalPatients: store.users.filter(item => item.role === 'Patient').length, recentDoctors: store.doctors.slice(0, 5), upcomingAppointments: user ? visible.filter(item => item.status === 'Scheduled').slice(0, 5) : [] }); }
  if (resource === 'doctors') {
    if (!resourceId && method === 'GET') { const search = (url.searchParams.get('searchTerm') ?? '').toLowerCase(); const specialty = (url.searchParams.get('specialty') ?? '').toLowerCase(); return done(page(store.doctors.filter(item => `${item.fullName} ${item.medicalLicenseNumber}`.toLowerCase().includes(search) && item.medicalSpecialty.toLowerCase().includes(specialty) && (!url.searchParams.has('isActive') || String(item.isActive) === url.searchParams.get('isActive'))), url.searchParams)); }
    if (!resourceId && method === 'POST') { admin(); if (store.users.some(item => item.email.toLowerCase() === String(body.email).toLowerCase())) fail('Email already exists.'); if (store.doctors.some(item => item.medicalLicenseNumber.toLowerCase() === String(body.medicalLicenseNumber).toLowerCase())) fail('Medical license number already exists.'); const userId = id(); store.users.push({ id: userId, firstName: body.firstName, lastName: body.lastName, email: body.email, password: body.password, phoneNumber: body.phoneNumber, role: 'Doctor', isActive: true }); const doctorId = id(); store.doctors.push({ id: doctorId, userId, firstName: body.firstName, lastName: body.lastName, fullName: `${body.firstName} ${body.lastName}`, email: body.email, medicalSpecialty: body.medicalSpecialty, medicalLicenseNumber: body.medicalLicenseNumber, consultationFee: body.consultationFee, officeAddress: body.officeAddress, isActive: true }); store.schedules[doctorId] = []; return done(); }
    const doctor = store.doctors.find(item => item.id === resourceId) ?? fail('Doctor not found.', 404);
    if (action === 'slots' && method === 'GET') return done(slots(store, doctor.id, url.searchParams.get('date') ?? ''));
    if (action === 'schedule') { const current = requireUser(); if (!['Admin', 'SuperAdmin'].includes(current.role) && current.id !== doctor.userId) fail('Access denied.', 403); if (method === 'GET') return done(store.schedules[doctor.id] ?? []); if (method === 'PUT') { if (minutes(body.endTime) - minutes(body.startTime) < body.slotDurationMinutes || body.slotDurationMinutes < 5 || body.slotDurationMinutes > 480) fail('Please provide valid working hours and slot duration.'); store.schedules[doctor.id] = [...(store.schedules[doctor.id] ?? []).filter(item => item.dayOfWeek !== body.dayOfWeek), body as Schedule].sort((left, right) => left.dayOfWeek - right.dayOfWeek); return done(); } if (method === 'DELETE') { store.schedules[doctor.id] = (store.schedules[doctor.id] ?? []).filter(item => item.dayOfWeek !== Number(parts[3])); return done(); } }
    if (method === 'GET') return done(doctor);
    if (method === 'PUT') { const current = requireUser(); if (!['Admin', 'SuperAdmin'].includes(current.role) && current.id !== doctor.userId) fail('Access denied.', 403); Object.assign(doctor, body, { fullName: `${body.firstName} ${body.lastName}` }); return done(); }
    if (method === 'DELETE') { admin(); store.doctors = store.doctors.filter(item => item.id !== doctor.id); return done(); }
  }
  if (resource === 'appointments') {
    const current = requireUser(); const visible = (item: Appointment) => current.role === 'Patient' ? item.patientId === current.id : current.role === 'Doctor' ? store.doctors.some(doctor => doctor.id === item.doctorId && doctor.userId === current.id) : true;
    if (!resourceId && method === 'GET') { const status = url.searchParams.get('status'); const from = url.searchParams.get('fromDateUtc'); const to = url.searchParams.get('toDateUtc'); return done(page(store.appointments.filter(item => visible(item) && (!status || item.status === status) && (!from || item.startUtc.slice(0, 10) >= from) && (!to || item.startUtc.slice(0, 10) <= to)), url.searchParams)); }
    if (!resourceId && method === 'POST') { requireRole('Patient', 'Receptionist', 'Admin', 'SuperAdmin'); const doctor = store.doctors.find(item => item.id === body.doctorId && item.isActive) ?? fail('Doctor not found.', 404); const patient = store.users.find(item => item.id === (current.role === 'Patient' ? current.id : body.patientId) && item.role === 'Patient') ?? fail('Patient not found.', 404); const start = new Date(body.startTimeUtc); if (Number.isNaN(start.getTime())) fail('Invalid appointment time.'); const date = start.toISOString().slice(0, 10); if (!slots(store, doctor.id, date).some(item => item.startTimeUtc === body.startTimeUtc && item.endTimeUtc === body.endTimeUtc)) fail('This time slot is unavailable.'); const appointment: Appointment = { id: id(), patientId: patient.id, patientName: `${patient.firstName} ${patient.lastName}`, doctorId: doctor.id, doctorName: doctor.fullName, startUtc: body.startTimeUtc, endUtc: body.endTimeUtc, status: 'Scheduled', reasonForVisit: body.reasonForVisit, cancellationReason: null }; store.appointments.push(appointment); return done(appointment); }
    const appointment = store.appointments.find(item => item.id === resourceId && visible(item)) ?? fail('Appointment not found.', 404);
    if (method === 'GET') return done(appointment);
    if (method === 'POST' && action) { if (appointment.status !== 'Scheduled') fail('Appointment is no longer scheduled.'); if (action !== 'cancel') requireRole('Doctor', 'Receptionist', 'Admin', 'SuperAdmin'); if (action === 'cancel' && !String(body.reason ?? '').trim()) fail('Cancellation reason is required.'); appointment.status = action === 'cancel' ? 'Cancelled' : action === 'complete' ? 'Completed' : 'NoShow'; if (action === 'cancel') appointment.cancellationReason = body.reason; return done(); }
  }
  if (resource === 'patients') {
    requireRole('Doctor', 'Receptionist', 'Admin', 'SuperAdmin');
    if (resourceId === 'reports') { const search = (url.searchParams.get('searchTerm') ?? '').toLowerCase(); return done(page(store.users.filter(item => item.role === 'Patient' && `${item.firstName} ${item.lastName} ${item.nationalCode ?? ''} ${item.phoneNumber}`.toLowerCase().includes(search)).map(item => { const bookings = store.appointments.filter(appointment => appointment.patientId === item.id); return { patientId: item.id, fullName: `${item.firstName} ${item.lastName}`, nationalCode: item.nationalCode ?? '', phoneNumber: item.phoneNumber, totalAppointmentsCount: bookings.length, lastAppointmentDateUtc: bookings.map(appointment => appointment.startUtc).sort().at(-1) ?? null }; }), url.searchParams)); }
    if (method === 'POST') { requireRole('Receptionist', 'Admin', 'SuperAdmin'); if (store.users.some(item => item.email === body.email || item.nationalCode === body.nationalCode)) fail('Email or national code already exists.'); store.users.push({ id: id(), firstName: body.firstName, lastName: body.lastName, email: body.email, password: body.password, phoneNumber: body.phoneNumber, nationalCode: body.nationalCode, dateOfBirth: body.dateOfBirth, gender: body.gender, bloodGroup: body.bloodGroup, medicalInsuranceNumber: body.medicalInsuranceNumber, role: 'Patient', isActive: true }); return done(); }
  }
  if (resource === 'staff') {
    admin();
    if (!resourceId && method === 'GET') return done(page(store.staff, url.searchParams));
    if (!resourceId && method === 'POST') { if (store.users.some(item => item.email === body.email)) fail('Email already exists.'); if (body.role === 'Admin' && user?.role !== 'SuperAdmin') fail('Access denied.', 403); const userId = id(); store.users.push({ id: userId, firstName: body.email.split('@')[0], lastName: '', email: body.email, password: body.password, phoneNumber: body.phoneNumber, role: body.role, isActive: true }); store.staff.push({ id: userId, email: body.email, phoneNumber: body.phoneNumber, role: body.role, isActive: true, createdAtUtc: new Date().toISOString() }); return done(); }
    const member = store.staff.find(item => item.id === resourceId) ?? fail('Staff member not found.', 404); const staffUser = store.users.find(item => item.id === member.id);
    if (method === 'GET') return done(member);
    if (method === 'PUT') { if (body.role !== member.role && user?.role !== 'SuperAdmin') fail('Access denied.', 403); Object.assign(member, body); if (staffUser) Object.assign(staffUser, body); return done(); }
    if (method === 'DELETE') { store.staff = store.staff.filter(item => item.id !== resourceId); store.users = store.users.filter(item => item.id !== resourceId); return done(); }
    if (action === 'status') { member.isActive = !member.isActive; if (staffUser) staffUser.isActive = member.isActive; return done(); }
    if (action === 'reset-password') { if (staffUser) staffUser.password = body.newPassword; return done(); }
  }
  return fail(`Mock endpoint not found: ${method} ${url.pathname}`, 404);
}
