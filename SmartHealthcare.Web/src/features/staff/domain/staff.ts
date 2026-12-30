import type { PagedResult } from '../../../shared/types/pagination';
export interface Staff { id: string; email: string; phoneNumber: string | null; role: string; isActive: boolean; createdAtUtc: string }
export interface StaffUpdate { email: string; phoneNumber: string; role: string }
export interface StaffCreate extends StaffUpdate { password: string }
export interface StaffRepository { list(page: number, signal?: AbortSignal): Promise<PagedResult<Staff>>; get(id: string, signal?: AbortSignal): Promise<Staff>; create(input: StaffCreate): Promise<void>; update(id: string, input: StaffUpdate): Promise<void>; delete(id: string): Promise<void>; toggleStatus(id: string): Promise<void>; resetPassword(id: string, password: string): Promise<void> }
