import { ApiError, request, requestVoid } from '../../../shared/api/client';
import { endpoints } from '../../../shared/api/endpoints';
import { clearAuthToken, getAuthToken, getRefreshToken, setAuthToken, setRefreshToken } from '../../../shared/api/tokenStorage';
import { AccountLockedError, type AuthRepository, type Session } from '../domain/session';

interface AuthSessionPayload extends Session {
  token?: string | null;
  refreshToken?: string | null;
  expiresAtUtc?: string | null;
}

function saveSessionTokens(payload: AuthSessionPayload): Session {
  if (payload.token) setAuthToken(payload.token);
  if (payload.refreshToken) setRefreshToken(payload.refreshToken);
  return {
    userId: payload.userId,
    fullName: payload.fullName,
    email: payload.email,
    role: payload.role,
  };
}

export const authRepository: AuthRepository = {
  session: async () => {
    if (import.meta.env.VITE_USE_MOCK === 'false' && !getAuthToken() && !getRefreshToken()) return null;
    try {
      return await request<Session>(endpoints.session);
    } catch (error) {
      if (error instanceof ApiError && error.status === 401) {
        clearAuthToken();
        return null;
      }
      throw error;
    }
  },
  login: async input => {
    try {
      const payload = await request<AuthSessionPayload>(endpoints.login, {
        method: 'POST',
        body: JSON.stringify(input),
      });
      return saveSessionTokens(payload);
    } catch (error) {
      if (error instanceof ApiError && error.status === 423) throw new AccountLockedError();
      throw error;
    }
  },
  register: async input => {
    const payload = await request<AuthSessionPayload>(endpoints.register, {
      method: 'POST',
      body: JSON.stringify(input),
    });
    return saveSessionTokens(payload);
  },
  logout: async () => {
    const refreshToken = getRefreshToken();
    try {
      await requestVoid(endpoints.logout, {
        method: 'POST',
        body: JSON.stringify({ refreshToken }),
      });
    } finally {
      clearAuthToken();
    }
  },
};
