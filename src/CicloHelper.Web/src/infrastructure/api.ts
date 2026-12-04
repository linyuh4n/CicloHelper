 import { getConfig } from "./config";
 
 export interface ApiRequestOptions extends RequestInit {
   params?: Record<string, string>;
 }
 
 export interface ApiError extends Error {
   status?: number;
   detail?: string;
 }
 
 // Menstrual Tracking Types
 export interface MenstrualPeriodResponse {
   id: string;
   startDate: string; // DateOnly as string (YYYY-MM-DD)
   endDate: string | null;
   isOngoing: boolean;
   durationDays: number | null;
   createdAt: string; // DateTimeOffset as ISO string
   updatedAt: string | null;
 }
 
 export interface GetMenstrualPeriodsResponse {
   periods: MenstrualPeriodResponse[];
   totalCount: number;
   page: number;
   pageSize: number;
 }
 
 export interface CreateMenstrualPeriodRequest {
   startDate: string; // YYYY-MM-DD
   endDate?: string; // YYYY-MM-DD
 }
 
 export interface UpdateMenstrualPeriodRequest {
   startDate: string; // YYYY-MM-DD
   endDate?: string; // YYYY-MM-DD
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
 
   async put<T>(endpoint: string, body: unknown): Promise<T> {
     const response = await fetch(this.buildUrl(endpoint), {
       method: "PUT",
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
 
   // Menstrual Tracking API
   async getMenstrualPeriods(page = 1, pageSize = 20): Promise<GetMenstrualPeriodsResponse> {
     return this.get<GetMenstrualPeriodsResponse>("/api/v1/menstrual-periods", {
       page: page.toString(),
       pageSize: pageSize.toString(),
     });
   }
 
   async getMenstrualPeriodById(id: string): Promise<MenstrualPeriodResponse> {
     return this.get<MenstrualPeriodResponse>(`/api/v1/menstrual-periods/${id}`);
   }
 
   async createMenstrualPeriod(request: CreateMenstrualPeriodRequest): Promise<MenstrualPeriodResponse> {
     return this.post<MenstrualPeriodResponse>("/api/v1/menstrual-periods", request);
   }
 
   async updateMenstrualPeriod(id: string, request: UpdateMenstrualPeriodRequest): Promise<MenstrualPeriodResponse> {
     return this.put<MenstrualPeriodResponse>(`/api/v1/menstrual-periods/${id}`, request);
   }
 
   async deleteMenstrualPeriod(id: string): Promise<void> {
     return this.delete<void>(`/api/v1/menstrual-periods/${id}`);
   }
 }
 
 export const api = new ApiClient();
