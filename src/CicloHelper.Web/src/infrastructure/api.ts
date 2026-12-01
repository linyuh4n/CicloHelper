import { getConfig } from "./config";

export interface ApiRequestOptions extends RequestInit {
  params?: Record<string, string>;
}

export interface ApiError extends Error {
  status?: number;
  detail?: string;
}

class ApiClient {
  private baseUrl: string;

  constructor() {
    this.baseUrl = getConfig().apiBaseUrl;
  }

  private buildUrl(endpoint: string, params?: Record<string, string>): string {
    const url = new URL(endpoint, this.baseUrl);
    if (params) {
      Object.entries(params).forEach(([key, value]) => {
        url.searchParams.append(key, value);
      });
    }
    return url.toString();
  }

  private async handleResponse<T>(response: Response): Promise<T> {
    if (!response.ok) {
      let detail: string | undefined;
      try {
        const data = await response.json();
        detail = data.detail || data.message;
      } catch {
        detail = response.statusText;
      }
      const error: ApiError = new Error(detail || "Request failed");
      error.status = response.status;
      error.detail = detail;
      throw error;
    }

    if (response.status === 204) {
      return undefined as T;
    }
    return response.json();
  }

  async get<T>(endpoint: string, params?: Record<string, string>): Promise<T> {
    const response = await fetch(this.buildUrl(endpoint, params), {
      method: "GET",
      credentials: "include",
      headers: {
        Accept: "application/json",
      },
    });
    return this.handleResponse<T>(response);
  }

  async post<T>(endpoint: string, body: unknown): Promise<T> {
    const response = await fetch(this.buildUrl(endpoint), {
      method: "POST",
      credentials: "include",
      headers: {
        "Content-Type": "application/json",
        Accept: "application/json",
      },
      body: JSON.stringify(body),
    });
    return this.handleResponse<T>(response);
  }

  async delete<T>(endpoint: string): Promise<T> {
    const response = await fetch(this.buildUrl(endpoint), {
      method: "DELETE",
      credentials: "include",
      headers: {
        Accept: "application/json",
      },
    });
    return this.handleResponse<T>(response);
  }
}

export const api = new ApiClient();
