import { request, requestVoid } from '../../../shared/api/client';
import { endpoints } from '../../../shared/api/endpoints';
import type { Staff, StaffRepository } from '../domain/staff';
import type { PagedResult } from '../../../shared/types/pagination';
export const staffRepository: StaffRepository = {
  list: (page, signal) => request<PagedResult<Staff>>(`${endpoints.staff}?${new URLSearchParams({ page: String(page) })}`, { signal }), get: (id, signal) => request<Staff>(endpoints.staffMember(id), { signal }),
  create: input => requestVoid(endpoints.staff, { method: 'POST', body: JSON.stringify(input) }),
  update: (id, input) => requestVoid(endpoints.staffMember(id), { method: 'PUT', body: JSON.stringify(input) }),
  delete: id => requestVoid(endpoints.staffMember(id), { method: 'DELETE' }),
  toggleStatus: id => requestVoid(endpoints.staffStatus(id), { method: 'POST' }),
  resetPassword: (id, password) => requestVoid(endpoints.staffPassword(id), { method: 'POST', body: JSON.stringify({ newPassword: password }) }),
};
