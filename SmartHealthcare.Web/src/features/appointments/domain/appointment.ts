import type { PagedResult } from '../../../shared/types/pagination';
export interface Appointment { id: string; patientId: string; patientName: string; doctorId: string; doctorName: string; startUtc: string; endUtc: string; status: string; reasonForVisit: string | null; cancellationReason: string | null }
export interface AppointmentFilters { page: number; status: string; fromDateUtc: string; toDateUtc: string }
export interface Booking { patientId?: string; doctorId: string; startTimeUtc: string; endTimeUtc: string; reasonForVisit: string }
export type AppointmentAction = 'cancel' | 'complete' | 'no-show';
export interface AppointmentRepository { list(filters: AppointmentFilters, signal?: AbortSignal): Promise<PagedResult<Appointment>>; get(id: string, signal?: AbortSignal): Promise<Appointment>; book(input: Booking): Promise<Appointment>; act(id: string, action: AppointmentAction, reason?: string): Promise<void> }
