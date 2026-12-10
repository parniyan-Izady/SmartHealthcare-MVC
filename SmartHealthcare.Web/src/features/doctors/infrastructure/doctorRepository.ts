import { request, requestVoid } from '../../../shared/api/client';
import { endpoints } from '../../../shared/api/endpoints';
import type { Doctor, DoctorRepository } from '../domain/doctor';
import type { PagedResult } from '../../../shared/types/pagination';
export const doctorRepository: DoctorRepository = {
  list: filters => { const params = new URLSearchParams({ searchTerm: filters.searchTerm, specialty: filters.specialty, page: String(filters.page), pageSize: String(filters.pageSize) }); if (filters.isActive !== undefined) params.set('isActive', String(filters.isActive)); return request<PagedResult<Doctor>>(`${endpoints.doctors}?${params}`); },
  get: id => request<Doctor>(endpoints.doctor(id)),
  create: input => requestVoid(endpoints.doctors, { method: 'POST', body: JSON.stringify(input) }),
  update: (id, input) => requestVoid(endpoints.doctor(id), { method: 'PUT', body: JSON.stringify(input) }),
  delete: id => requestVoid(endpoints.doctor(id), { method: 'DELETE' }),
};
