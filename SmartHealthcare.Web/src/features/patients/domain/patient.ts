import type { PagedResult } from '../../../shared/types/pagination';
export interface PatientReport { patientId: string; fullName: string; nationalCode: string; phoneNumber: string; totalAppointmentsCount: number; lastAppointmentDateUtc: string | null }
export interface PatientRepository { reports(search: string, page: number, pageSize?: number, signal?: AbortSignal): Promise<PagedResult<PatientReport>> }
