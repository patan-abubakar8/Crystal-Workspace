import { APP_CONFIG } from '../config';

export class ApiError extends Error {
  public statusCode: number;
  public details?: unknown;

  constructor(message: string, statusCode: number, details?: unknown) {
    super(message);
    this.name = 'ApiError';
    this.statusCode = statusCode;
    this.details = details;
  }
}

interface RequestOptions extends RequestInit {
  requiresAuth?: boolean;
}

class HttpClient {
  private baseUrl: string;

  constructor(baseUrl: string) {
    this.baseUrl = baseUrl;
  }

  private getToken(): string | null {
    try {
      return localStorage.getItem(APP_CONFIG.AUTH_TOKEN_KEY);
    } catch {
      return null;
    }
  }

  private async send(endpoint: string, options: RequestOptions = {}): Promise<unknown> {
    const { requiresAuth = true, headers = {}, ...rest } = options;

    const finalHeaders: Record<string, string> = {
      'Content-Type': 'application/json',
      Accept: 'application/json',
      ...(headers as Record<string, string>),
    };

    if (requiresAuth) {
      const token = this.getToken();
      if (token) {
        finalHeaders['Authorization'] = `Bearer ${token}`;
      }
    }

    const url = `${this.baseUrl}${endpoint.startsWith('/') ? endpoint : `/${endpoint}`}`;

    try {
      const response = await fetch(url, {
        headers: finalHeaders,
        ...rest,
      });

      const responseData = await response.json().catch(() => null);

      if (!response.ok) {
        const errorMsg =
          responseData?.error ||
          responseData?.message ||
          `Request failed with status ${response.status}`;
        throw new ApiError(errorMsg, response.status, responseData);
      }

      return responseData;
    } catch (err) {
      if (err instanceof ApiError) {
        throw err;
      }
      throw new ApiError(
        (err as Error).message || 'Network connection error. Is the backend server running?',
        0
      );
    }
  }

  public async request<T>(endpoint: string, options: RequestOptions = {}): Promise<T> {
    const responseData = await this.send(endpoint, options);
    if (responseData && typeof responseData === 'object' && 'data' in responseData) {
      return (responseData as { data: T }).data;
    }
    return responseData as T;
  }

  public async getWithMeta<T>(
    endpoint: string,
    options?: RequestOptions
  ): Promise<{ data: T; meta?: { page?: number; page_size?: number; total?: number; total_page?: number } }> {
    return this.send(endpoint, { method: 'GET', ...options }) as Promise<{
      data: T;
      meta?: { page?: number; page_size?: number; total?: number; total_page?: number };
    }>;
  }

  public async getBlob(endpoint: string, options: RequestOptions = {}): Promise<Blob> {
    const { requiresAuth = true, headers = {}, ...rest } = options;
    const finalHeaders: Record<string, string> = {
      Accept: '*/*',
      ...(headers as Record<string, string>),
    };
    if (requiresAuth) {
      const token = this.getToken();
      if (token) {
        finalHeaders['Authorization'] = `Bearer ${token}`;
      }
    }

    const url = `${this.baseUrl}${endpoint.startsWith('/') ? endpoint : `/${endpoint}`}`;
    try {
      const response = await fetch(url, { headers: finalHeaders, ...rest });
      if (!response.ok) {
        const responseData = await response.json().catch(() => null);
        throw new ApiError(
          responseData?.error || responseData?.message || `Request failed with status ${response.status}`,
          response.status,
          responseData
        );
      }
      return response.blob();
    } catch (err) {
      if (err instanceof ApiError) {
        throw err;
      }
      throw new ApiError(
        (err as Error).message || 'Network connection error. Is the backend server running?',
        0
      );
    }
  }

  public get<T>(endpoint: string, options?: RequestOptions): Promise<T> {
    return this.request<T>(endpoint, { method: 'GET', ...options });
  }

  public post<T>(endpoint: string, body?: unknown, options?: RequestOptions): Promise<T> {
    return this.request<T>(endpoint, {
      method: 'POST',
      body: body ? JSON.stringify(body) : undefined,
      ...options,
    });
  }

  /**
   * Posts multipart form data. The browser sets the boundary, so no
   * Content-Type header is sent here.
   */
  public async postForm<T>(endpoint: string, formData: FormData): Promise<T> {
    const headers: Record<string, string> = { Accept: 'application/json' };
    const token = this.getToken();
    if (token) {
      headers['Authorization'] = `Bearer ${token}`;
    }

    const url = `${this.baseUrl}${endpoint.startsWith('/') ? endpoint : `/${endpoint}`}`;

    try {
      const response = await fetch(url, { method: 'POST', body: formData, headers });
      const responseData = await response.json().catch(() => null);

      if (!response.ok) {
        throw new ApiError(
          responseData?.error ||
            responseData?.message ||
            `Request failed with status ${response.status}`,
          response.status,
          responseData
        );
      }

      if (responseData && typeof responseData === 'object' && 'data' in responseData) {
        return (responseData as { data: T }).data;
      }

      return responseData as T;
    } catch (err) {
      if (err instanceof ApiError) {
        throw err;
      }
      throw new ApiError((err as Error).message || 'Network connection error.', 0);
    }
  }

  public put<T>(endpoint: string, body?: unknown, options?: RequestOptions): Promise<T> {
    return this.request<T>(endpoint, {
      method: 'PUT',
      body: body ? JSON.stringify(body) : undefined,
      ...options,
    });
  }

  public patch<T>(endpoint: string, body?: unknown, options?: RequestOptions): Promise<T> {
    return this.request<T>(endpoint, {
      method: 'PATCH',
      body: body ? JSON.stringify(body) : undefined,
      ...options,
    });
  }

  public delete<T>(endpoint: string, options?: RequestOptions): Promise<T> {
    return this.request<T>(endpoint, { method: 'DELETE', ...options });
  }
}

export const apiClient = new HttpClient(APP_CONFIG.API_BASE_URL);