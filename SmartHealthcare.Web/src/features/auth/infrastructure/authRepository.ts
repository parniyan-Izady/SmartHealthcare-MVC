import { ApiError, request, requestVoid } from '../../../shared/api/client';
import { endpoints } from '../../../shared/api/endpoints';
import { AccountLockedError, type AuthRepository, type Session } from '../domain/session';
export const authRepository: AuthRepository = {
  session: async () => { try { return await request<Session>(endpoints.session); } catch (error) { if (error instanceof ApiError && error.status === 401) return null; throw error; } },
  login: async input => { try { return await request<Session>(endpoints.login, { method: 'POST', body: JSON.stringify(input) }); } catch (error) { if (error instanceof ApiError && error.status === 423) throw new AccountLockedError(); throw error; } },
  register: input => request<Session>(endpoints.register, { method: 'POST', body: JSON.stringify(input) }),
  logout: () => requestVoid(endpoints.logout, { method: 'POST' }),
};
