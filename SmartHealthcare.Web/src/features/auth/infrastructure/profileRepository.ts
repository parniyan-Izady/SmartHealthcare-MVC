import { request } from '../../../shared/api/client';
import { endpoints } from '../../../shared/api/endpoints';
import type { Session } from '../domain/session';
export interface Profile { firstName: string; lastName: string; email: string; phoneNumber: string; role: string; medicalSpecialty: string; consultationFee: number; officeAddress: string }
export const profileRepository = { get: () => request<Profile>(endpoints.profile), save: (profile: Profile) => request<Session>(endpoints.profile, { method: 'PUT', body: JSON.stringify(profile) }) };
