import axios from 'axios';
import { authStore } from '../store/authStore';

export const API_BASE = import.meta.env.VITE_API_BASE ?? '/api';

export function buildApiUrl(path: string): string {
  if (/^https?:\/\//i.test(path)) {
    return path;
  }

  return `${API_BASE}${path.startsWith('/') ? path : `/${path}`}`;
}

export const apiClient = axios.create({
  baseURL: API_BASE,
});

// ── Silent token refresh ───────────────────────────────────────────────────────
// Tokens expire in 1h. Silently refresh when within 10 minutes of expiry.
// A single shared promise prevents concurrent requests from each triggering refresh.

const REFRESH_THRESHOLD_MS = 10 * 60 * 1000; // 10 minutes
let refreshPromise: Promise<void> | null = null;

async function maybeRefreshToken(): Promise<void> {
  const token = authStore.getToken();
  if (!token) return;

  try {
    const payload = JSON.parse(atob(token.split('.')[1])) as { exp?: number };
    if (typeof payload.exp !== 'number') return;

    const expiresInMs = payload.exp * 1000 - Date.now();
    if (expiresInMs > REFRESH_THRESHOLD_MS || expiresInMs <= 0) return;

    if (!refreshPromise) {
      refreshPromise = (async () => {
        try {
          const res = await axios.post<import('../types').ApiResponse<import('../types').LoginResponse>>(
            `${API_BASE}/auth/refresh`,
            {},
            { headers: { Authorization: `Bearer ${token}` } },
          );
          const fresh = res.data.data!;
          authStore.setAuth(fresh);
        } catch {
          // Silent — next 401 will clear auth and redirect to login
        } finally {
          refreshPromise = null;
        }
      })();
    }

    await refreshPromise;
  } catch {
    // Malformed token payload — ignore
  }
}

apiClient.interceptors.request.use(async (config) => {
  const url = typeof config.url === 'string' ? config.url : '';
  if (!url.includes('/auth/login') && !url.includes('/auth/refresh')) {
    await maybeRefreshToken();
  }

  const token = authStore.getToken();
  if (token) {
    config.headers.set('Authorization', `Bearer ${token}`);
  }

  if (config.data instanceof FormData) {
    config.headers.delete('Content-Type');
  } else if (config.data !== undefined && !config.headers.has('Content-Type')) {
    config.headers.set('Content-Type', 'application/json');
  }

  return config;
});

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    const isLoginEndpoint = (error.config?.url as string | undefined)?.includes('/auth/login');
    if (error.response?.status === 401 && !isLoginEndpoint) {
      authStore.clearAuth();
      window.location.assign('/login');
    }

    return Promise.reject(error);
  },
);
