import { request, requestVoid } from '../../../shared/api/client';
import { endpoints } from '../../../shared/api/endpoints';
export interface Schedule { dayOfWeek: number; startTime: string; endTime: string; slotDurationMinutes: number }
export interface Slot { startTimeUtc: string; endTimeUtc: string; label: string }
export const scheduleRepository = {
  list: (id: string) => request<Schedule[]>(endpoints.doctorSchedule(id)),
  save: (id: string, input: Schedule) => requestVoid(endpoints.doctorSchedule(id), { method: 'PUT', body: JSON.stringify(input) }),
  remove: (id: string, day: number) => requestVoid(endpoints.doctorScheduleDay(id, day), { method: 'DELETE' }),
  slots: (id: string, date: string) => request<Slot[]>(endpoints.doctorSlots(id, date)),
};
