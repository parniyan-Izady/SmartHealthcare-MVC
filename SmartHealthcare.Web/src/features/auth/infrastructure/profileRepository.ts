import { request } from '../../../shared/api/client';
import { endpoints } from '../../../shared/api/endpoints';
import { setAuthToken, setRefreshToken } from '../../../shared/api/tokenStorage';
import type { Session } from '../domain/session';

export interface Profile {
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  role: string;
  medicalSpecialty: string;
  consultationFee: number;
  officeAddress: string;
}

interface ProfileSessionPayload extends Session {
  token?: string | null;
  refreshToken?: string | null;
}

export const profileRepository = {
  get: () => request<Profile>(endpoints.profile),
  save: async (profile: Profile): Promise<Session> => {
    const payload = await request<ProfileSessionPayload>(endpoints.profile, {
      method: 'PUT',
      body: JSON.stringify(profile),
    });
    if (payload.token) setAuthToken(payload.token);
    if (payload.refreshToken) setRefreshToken(payload.refreshToken);
    return {
      userId: payload.userId,
      fullName: payload.fullName,
      email: payload.email,
      role: payload.role,
    };
  },
};
