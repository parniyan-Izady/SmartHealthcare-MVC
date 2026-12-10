export const endpoints = {
  session: '/auth/me', login: '/auth/login', register: '/auth/register', logout: '/auth/logout',
  dashboard: '/dashboard', doctors: '/doctors', appointments: '/appointments', patients: '/patients/reports', staff: '/staff',
  doctor: (id: string) => `/doctors/${encodeURIComponent(id)}`,
  appointment: (id: string) => `/appointments/${encodeURIComponent(id)}`,
  appointmentAction: (id: string, action: 'cancel' | 'complete' | 'no-show') => `/appointments/${encodeURIComponent(id)}/${action}`,
  staffMember: (id: string) => `/staff/${encodeURIComponent(id)}`,
  staffPassword: (id: string) => `/staff/${encodeURIComponent(id)}/reset-password`,
  staffStatus: (id: string) => `/staff/${encodeURIComponent(id)}/status`,
  profile: '/profile', patientCreate: '/patients',
  doctorSchedule: (id: string) => `/doctors/${encodeURIComponent(id)}/schedule`,
  doctorScheduleDay: (id: string, day: number) => `/doctors/${encodeURIComponent(id)}/schedule/${day}`,
  doctorSlots: (id: string, date: string) => `/doctors/${encodeURIComponent(id)}/slots?${new URLSearchParams({ date })}`,
} as const;
