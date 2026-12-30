import { ApiError } from './errors';
import { clearAuthToken, getAuthToken, getRefreshToken, setAuthToken, setRefreshToken } from './tokenStorage';

export { ApiError } from './errors';

const baseUrl = (import.meta.env.VITE_API_BASE_URL || '/api').replace(/\/$/, '');

let onUnauthorized: (() => void) | null = null;
let refreshInFlight: Promise<boolean> | null = null;

export function setUnauthorizedHandler(handler: (() => void) | null): void {
  onUnauthorized = handler;
}

async function tryRefreshSession(): Promise<boolean> {
  const refreshToken = getRefreshToken();
  if (!refreshToken) return false;

  if (!refreshInFlight) {
    refreshInFlight = (async () => {
      try {
        const res = await fetch(`${baseUrl}/auth/refresh`, {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ refreshToken }),
        });
        if (!res.ok) return false;
        const data = await res.json().catch(() => null);
        if (data && typeof data === 'object' && 'token' in data && typeof data.token === 'string') {
          setAuthToken(data.token);
          if ('refreshToken' in data && typeof data.refreshToken === 'string') {
            setRefreshToken(data.refreshToken);
          }
          return true;
        }
        return false;
      } catch {
        return false;
      } finally {
        refreshInFlight = null;
      }
    })();
  }

  return refreshInFlight;
}

export async function request<T>(
  path: string,
  options: RequestInit = {},
  expectEmpty = false,
  isRetry = false,
): Promise<T> {
  if (import.meta.env.VITE_USE_MOCK !== 'false') {
    const { mockRequest } = await import('../../mocks/server');
    return mockRequest<T>(path, options);
  }

  const headers = new Headers(options.headers);
  if (options.body && !headers.has('Content-Type')) headers.set('Content-Type', 'application/json');

  const token = getAuthToken();
  if (token && !headers.has('Authorization')) headers.set('Authorization', `Bearer ${token}`);

  const response = await fetch(`${baseUrl}${path}`, { ...options, headers });

  if (
    response.status === 401 &&
    !isRetry &&
    path !== '/auth/login' &&
    path !== '/auth/register' &&
    path !== '/auth/refresh' &&
    path !== '/auth/logout'
  ) {
    const refreshed = await tryRefreshSession();
    if (refreshed) {
      return request<T>(path, options, expectEmpty, true);
    }
    clearAuthToken();
    onUnauthorized?.();
  }

  if (!response.ok) {
    let message = `Request failed (${response.status}).`;
    if (response.headers.get('content-type')?.includes('json')) {
      const data: unknown = await response.json().catch(() => null);
      if (data && typeof data === 'object') {
        if ('detail' in data && typeof data.detail === 'string') message = data.detail;
        else if ('message' in data && typeof data.message === 'string') message = data.message;
        else if ('title' in data && typeof data.title === 'string') message = data.title;
      }
    }
    throw new ApiError(message, response.status);
  }

  if (expectEmpty || response.status === 204) return undefined as T;
  if (!response.headers.get('content-type')?.includes('json')) {
    throw new ApiError('The API returned an unexpected response.', response.status);
  }
  return response.json() as Promise<T>;
}

export function requestVoid(path: string, options: RequestInit = {}): Promise<void> {
  return request<void>(path, options, true);
}
