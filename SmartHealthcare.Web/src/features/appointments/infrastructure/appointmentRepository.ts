import { request, requestVoid } from '../../../shared/api/client';
import { endpoints } from '../../../shared/api/endpoints';
import type { Appointment, AppointmentRepository } from '../domain/appointment';
import type { PagedResult } from '../../../shared/types/pagination';
export const appointmentRepository: AppointmentRepository = {
  list: (filters, signal) => { const params = new URLSearchParams({ page: String(filters.page) }); if (filters.status) params.set('status', filters.status); if (filters.fromDateUtc) params.set('fromDateUtc', filters.fromDateUtc); if (filters.toDateUtc) params.set('toDateUtc', filters.toDateUtc); return request<PagedResult<Appointment>>(`${endpoints.appointments}?${params}`, { signal }); },
  get: (id, signal) => request<Appointment>(endpoints.appointment(id), { signal }),
  book: input => request<Appointment>(endpoints.appointments, { method: 'POST', body: JSON.stringify(input) }),
  act: (id, action, reason) => requestVoid(endpoints.appointmentAction(id, action), { method: 'POST', ...(action === 'cancel' ? { body: JSON.stringify({ reason }) } : {}) }),
};
