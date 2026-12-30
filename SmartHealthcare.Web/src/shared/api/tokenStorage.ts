export const authTokenKey = 'smarthealthcare.jwt';
export const refreshTokenKey = 'smarthealthcare.refresh';

export function getAuthToken(): string | null {
  try {
    return localStorage.getItem(authTokenKey);
  } catch {
    return null;
  }
}

export function setAuthToken(token: string | null | undefined): void {
  try {
    if (token) localStorage.setItem(authTokenKey, token);
    else localStorage.removeItem(authTokenKey);
  } catch {
    // Ignore storage errors in restricted contexts.
  }
}

export function getRefreshToken(): string | null {
  try {
    return localStorage.getItem(refreshTokenKey);
  } catch {
    return null;
  }
}

export function setRefreshToken(token: string | null | undefined): void {
  try {
    if (token) localStorage.setItem(refreshTokenKey, token);
    else localStorage.removeItem(refreshTokenKey);
  } catch {
    // Ignore storage errors in restricted contexts.
  }
}

export function clearAuthToken(): void {
  setAuthToken(null);
  setRefreshToken(null);
}
