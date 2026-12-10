import type { Appointment } from '../../appointments/domain/appointment';
import type { Doctor } from '../../doctors/domain/doctor';
export interface Dashboard { totalDoctors: number; totalAppointments: number; totalPatients: number; recentDoctors: Doctor[]; upcomingAppointments: Appointment[] }
export interface DashboardRepository { get(): Promise<Dashboard> }
