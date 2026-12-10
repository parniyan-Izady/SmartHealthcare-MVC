import { createRootRoute, createRoute, createRouter, Outlet } from '@tanstack/react-router';
import { AppLayout } from './AppLayout';
import { DashboardPage } from '../features/dashboard/presentation/DashboardPage';
import { DoctorsPage } from '../features/doctors/presentation/DoctorsPage';
import { AppointmentsPage } from '../features/appointments/presentation/AppointmentsPage';
import { PatientsPage } from '../features/patients/presentation/PatientsPage';
import { StaffPage } from '../features/staff/presentation/StaffPage';
import { AuthPage } from '../features/auth/presentation/AuthPage';
import { BookPage } from '../features/appointments/presentation/BookPage';
import { DoctorCreatePage, DoctorDetailsPage, DoctorEditPage } from '../features/doctors/presentation/DoctorPages';
import { AppointmentDetailsPage } from '../features/appointments/presentation/AppointmentDetailsPage';
import { StaffCreatePage, StaffEditPage, StaffPasswordPage } from '../features/staff/presentation/StaffPages';
import { AccessDeniedPage, ErrorPage, LockoutPage, NotFoundPage, PrivacyPage } from '../features/information/presentation/InformationPages';
import { RouteGuard } from '../features/auth/presentation/RouteGuard';
import { ProfilePage } from '../features/auth/presentation/ProfilePage';
import { SchedulePage } from '../features/doctors/presentation/SchedulePage';
import { PatientCreatePage } from '../features/patients/presentation/PatientCreatePage';
import { PatientDashboardPage } from '../features/dashboard/presentation/PatientDashboardPage';
import { StaffDashboardPage } from '../features/dashboard/presentation/StaffDashboardPage';
const admins = ['Admin', 'SuperAdmin'];
const clinical = [...admins, 'Doctor', 'Receptionist'];
const booking = [...admins, 'Patient', 'Receptionist'];
const rootRoute = createRootRoute({ component: () => <AppLayout><Outlet /></AppLayout>, errorComponent: ErrorPage, notFoundComponent: NotFoundPage });
const routeTree = rootRoute.addChildren([
  createRoute({ getParentRoute: () => rootRoute, path: '/', component: DashboardPage }),
  createRoute({ getParentRoute: () => rootRoute, path: '/doctors', component: DoctorsPage }),
  createRoute({ getParentRoute: () => rootRoute, path: '/doctors/new', component: () => <RouteGuard roles={admins}><DoctorCreatePage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/doctors/$id', component: DoctorDetailsPage }),
  createRoute({ getParentRoute: () => rootRoute, path: '/doctors/$id/edit', component: () => <RouteGuard roles={[...admins, 'Doctor']}><DoctorEditPage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/doctors/$id/schedule', component: () => <RouteGuard roles={[...admins, 'Doctor']}><SchedulePage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/appointments', component: () => <RouteGuard><AppointmentsPage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/appointments/book', component: () => <RouteGuard roles={booking}><BookPage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/appointments/$id', component: () => <RouteGuard><AppointmentDetailsPage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/patients', component: () => <RouteGuard roles={clinical}><PatientsPage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/patients/new', component: () => <RouteGuard roles={[...admins, 'Receptionist']}><PatientCreatePage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/profile', component: () => <RouteGuard><ProfilePage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/patient', component: () => <RouteGuard roles={['Patient']}><PatientDashboardPage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/staff/dashboard', component: () => <RouteGuard roles={[...admins, 'Receptionist']}><StaffDashboardPage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/staff', component: () => <RouteGuard roles={admins}><StaffPage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/staff/new', component: () => <RouteGuard roles={admins}><StaffCreatePage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/staff/$id/edit', component: () => <RouteGuard roles={admins}><StaffEditPage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/staff/$id/password', component: () => <RouteGuard roles={admins}><StaffPasswordPage /></RouteGuard> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/login', component: () => <AuthPage mode="login" /> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/register', component: () => <AuthPage mode="register" /> }),
  createRoute({ getParentRoute: () => rootRoute, path: '/privacy', component: PrivacyPage }),
  createRoute({ getParentRoute: () => rootRoute, path: '/access-denied', component: AccessDeniedPage }),
  createRoute({ getParentRoute: () => rootRoute, path: '/locked', component: LockoutPage }),
]);
export const router = createRouter({ routeTree });
declare module '@tanstack/react-router' { interface Register { router: typeof router } }
