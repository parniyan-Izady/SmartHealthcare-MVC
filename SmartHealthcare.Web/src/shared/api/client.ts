import { mockRequest } from '../../mocks/server';
import { ApiError } from './errors';
export { ApiError } from './errors';
const baseUrl = (import.meta.env.VITE_API_BASE_URL || '/api').replace(/\/$/, '');
export async function request<T>(path: string, options: RequestInit = {}, expectEmpty = false): Promise<T> {
  if (import.meta.env.VITE_USE_MOCK !== 'false') return mockRequest<T>(path, options);
  const headers = new Headers(options.headers);
  if (options.body) headers.set('Content-Type', 'application/json');
  const response = await fetch(`${baseUrl}${path}`, { ...options, headers, credentials: 'include' });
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
  if (!response.headers.get('content-type')?.includes('json')) throw new ApiError('The API returned an unexpected response.', response.status);
  return response.json() as Promise<T>;
}
export function requestVoid(path: string, options: RequestInit = {}): Promise<void> { return request<void>(path, options, true); }
