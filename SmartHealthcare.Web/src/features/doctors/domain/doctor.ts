import type { PagedResult } from '../../../shared/types/pagination';
export interface Doctor { id: string; userId: string; firstName: string; lastName: string; fullName: string; email: string; medicalSpecialty: string; medicalLicenseNumber: string; consultationFee: number; officeAddress: string; isActive: boolean }
export interface DoctorFilters { searchTerm: string; specialty: string; page: number; pageSize: number; isActive?: boolean }
export interface DoctorUpdate { firstName: string; lastName: string; medicalSpecialty: string; consultationFee: number; officeAddress: string }
export interface DoctorCreate extends DoctorUpdate { email: string; password: string; phoneNumber: string; medicalLicenseNumber: string }
export interface DoctorRepository { list(filters: DoctorFilters, signal?: AbortSignal): Promise<PagedResult<Doctor>>; get(id: string, signal?: AbortSignal): Promise<Doctor>; create(input: DoctorCreate): Promise<void>; update(id: string, input: DoctorUpdate): Promise<void>; delete(id: string): Promise<void> }
