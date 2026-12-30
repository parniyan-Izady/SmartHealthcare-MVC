import { lazy, Suspense, type ReactNode } from 'react';
import { createRootRoute, createRoute, createRouter, Outlet } from '@tanstack/react-router';
import { AppLayout } from './AppLayout';
import { DashboardPage } from '../features/dashboard/presentation/DashboardPage';
import { DoctorsPage } from '../features/doctors/presentation/DoctorsPage';
import { AuthPage } from '../features/auth/presentation/AuthPage';
import { AccessDeniedPage, ErrorPage, LockoutPage, NotFoundPage, PrivacyPage } from '../features/information/presentation/InformationPages';
import { RouteGuard } from '../features/auth/presentation/RouteGuard';

const DoctorDetailsPage = lazy(() => import('../features/doctors/presentation/DoctorPages').then(m => ({ default: m.DoctorDetailsPage })));

const AppointmentsPage = lazy(() => import('../features/appointments/presentation/AppointmentsPage').then(m => ({ default: m.AppointmentsPage })));
const AppointmentDetailsPage = lazy(() => import('../features/appointments/presentation/AppointmentDetailsPage').then(m => ({ default: m.AppointmentDetailsPage })));
const BookPage = lazy(() => import('../features/appointments/presentation/BookPage').then(m => ({ default: m.BookPage })));
const DoctorCreatePage = lazy(() => import('../features/doctors/presentation/DoctorPages').then(m => ({ default: m.DoctorCreatePage })));
const DoctorEditPage = lazy(() => import('../features/doctors/presentation/DoctorPages').then(m => ({ default: m.DoctorEditPage })));
const SchedulePage = lazy(() => import('../features/doctors/presentation/SchedulePage').then(m => ({ default: m.SchedulePage })));
const PatientsPage = lazy(() => import('../features/patients/presentation/PatientsPage').then(m => ({ default: m.PatientsPage })));
const PatientCreatePage = lazy(() => import('../features/patients/presentation/PatientCreatePage').then(m => ({ default: m.PatientCreatePage })));
const StaffPage = lazy(() => import('../features/staff/presentation/StaffPage').then(m => ({ default: m.StaffPage })));
const StaffCreatePage = lazy(() => import('../features/staff/presentation/StaffPages').then(m => ({ default: m.StaffCreatePage })));
const StaffEditPage = lazy(() => import('../features/staff/presentation/StaffPages').then(m => ({ default: m.StaffEditPage })));
const StaffPasswordPage = lazy(() => import('../features/staff/presentation/StaffPages').then(m => ({ default: m.StaffPasswordPage })));
const ProfilePage = lazy(() => import('../features/auth/presentation/ProfilePage').then(m => ({ default: m.ProfilePage })));
const PatientDashboardPage = lazy(() => import('../features/dashboard/presentation/PatientDashboardPage').then(m => ({ default: m.PatientDashboardPage })));
const StaffDashboardPage = lazy(() => import('../features/dashboard/presentation/StaffDashboardPage').then(m => ({ default: m.StaffDashboardPage })));

function LazyPage({ children }: { children: ReactNode }) {
  return <Suspense fallback={<div className="state" role="status">Loading…</div>}>{children}</Suspense>;
}

const admins = ['Admin', 'SuperAdmin'];
const clinical = [...admins, 'Doctor', 'Receptionist'];
const booking = [...admins, 'Patient', 'Receptionist'];

const rootRoute = createRootRoute({
  component: () => <AppLayout><Outlet /></AppLayout>,
  errorComponent: ErrorPage,
  notFoundComponent: NotFoundPage,
});

const routeTree = rootRoute.addChildren([
  createRoute({ getParentRoute: () => rootRoute, path: '/', component: DashboardPage }),
  createRoute({
    getParentRoute: () => rootRoute,
    path: '/doctors',
    validateSearch: (search: Record<string, unknown>): { search?: string; specialty?: string; page?: number } => ({
      ...(typeof search.search === 'string' && search.search ? { search: search.search } : {}),
      ...(typeof search.specialty === 'string' && search.specialty ? { specialty: search.specialty } : {}),
      ...(Number(search.page) > 1 ? { page: Number(search.page) } : {}),
    }),
    component: DoctorsPage,
  }),
  createRoute({ getParentRoute: () => rootRoute, path: '/doctors/new', component: () => <RouteGuard roles={admins}><LazyPage><DoctorCreatePage /></LazyPage></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/doctors/$id', component: () => <LazyPage><DoctorDetailsPage /></LazyPage> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/doctors/$id/edit', component: () => <RouteGuard roles={[...admins, 'Doctor']}><LazyPage><DoctorEditPage /></LazyPage></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/doctors/$id/schedule', component: () => <RouteGuard roles={[...admins, 'Doctor']}><LazyPage><SchedulePage /></LazyPage></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/appointments', component: () => <RouteGuard><LazyPage><AppointmentsPage /></LazyPage></RouteGuard> }),
  createRoute({
    getParentRoute: () => rootRoute,
    path: '/appointments/book',
    validateSearch: (search: Record<string, unknown>): { doctorId?: string; patientId?: string } => ({
      ...(typeof search.doctorId === 'string' && search.doctorId ? { doctorId: search.doctorId } : {}),
      ...(typeof search.patientId === 'string' && search.patientId ? { patientId: search.patientId } : {}),
    }),
    component: () => <RouteGuard roles={booking}><LazyPage><BookPage /></LazyPage></RouteGuard>,
  }),
  createRoute({ getParentRoute: () => rootRoute, path: '/appointments/$id', component: () => <RouteGuard><LazyPage><AppointmentDetailsPage /></LazyPage></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/patients', component: () => <RouteGuard roles={clinical}><LazyPage><PatientsPage /></LazyPage></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/patients/new', component: () => <RouteGuard roles={[...admins, 'Receptionist']}><LazyPage><PatientCreatePage /></LazyPage></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/profile', component: () => <RouteGuard><LazyPage><ProfilePage /></LazyPage></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/patient', component: () => <RouteGuard roles={['Patient']}><LazyPage><PatientDashboardPage /></LazyPage></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/staff/dashboard', component: () => <RouteGuard roles={[...admins, 'Receptionist']}><LazyPage><StaffDashboardPage /></LazyPage></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/staff', component: () => <RouteGuard roles={admins}><LazyPage><StaffPage /></LazyPage></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/staff/new', component: () => <RouteGuard roles={admins}><LazyPage><StaffCreatePage /></LazyPage></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/staff/$id/edit', component: () => <RouteGuard roles={admins}><LazyPage><StaffEditPage /></LazyPage></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/staff/$id/password', component: () => <RouteGuard roles={admins}><LazyPage><StaffPasswordPage /></LazyPage></RouteGuard> }),
  createRoute({
    getParentRoute: () => rootRoute,
    path: '/login',
    validateSearch: (search: Record<string, unknown>): { returnUrl?: string } => ({
      ...(typeof search.returnUrl === 'string' && search.returnUrl ? { returnUrl: search.returnUrl } : {}),
    }),
    component: () => <AuthPage mode="login" />,
  }),
  createRoute({ getParentRoute: () => rootRoute, path: '/register', component: () => <AuthPage mode="register" /> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/privacy', component: PrivacyPage }),
  createRoute({ getParentRoute: () => rootRoute, path: '/access-denied', component: AccessDeniedPage }),
  createRoute({ getParentRoute: () => rootRoute, path: '/locked', component: LockoutPage }),
]);

export const router = createRouter({ routeTree });
declare module '@tanstack/react-router' { interface Register { router: typeof router } }
