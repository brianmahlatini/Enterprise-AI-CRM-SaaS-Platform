import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface AuthResult {
  accessToken: string;
  refreshToken: string;
  tenantId: string;
  userId: string;
  email: string;
  displayName: string;
}

export interface Customer {
  id: string;
  companyName: string;
  contactName: string;
  email: string;
  lifecycleStage: string;
  aiLeadScore: number;
}

export interface LeadScoreResult {
  score: number;
  rationale: string;
  recommendedNextStep: string;
}

export interface DashboardSummary {
  customerCount: number;
  qualifiedLeadCount: number;
  pipelineValue: number;
  unreadNotifications: number;
}

export interface TeamMessage {
  id: string;
  channel: string;
  body: string;
  createdAt: string;
}

export interface DocumentUploadTicket {
  documentId: string;
  storageKey: string;
  uploadUrl: string;
}

@Injectable({ providedIn: 'root' })
export class ApiClient {
  private readonly baseUrl = '/api';

  constructor(private readonly http: HttpClient) {}

  login(payload: { email: string; password: string; tenantSlug: string }): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.baseUrl}/auth/login`, payload);
  }

  refresh(refreshToken: string): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.baseUrl}/auth/refresh`, { refreshToken });
  }

  enableMfa(): Observable<{ secret: string; recoveryCode: string }> {
    return this.http.post<{ secret: string; recoveryCode: string }>(`${this.baseUrl}/auth/mfa/enable`, {});
  }

  googleLogin(payload: { tenantSlug: string; email: string; displayName: string; googleSubject: string }): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.baseUrl}/auth/google`, payload);
  }

  registerCompany(payload: {
    companyName: string;
    slug: string;
    ownerName: string;
    ownerEmail: string;
    password: string;
  }): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.baseUrl}/auth/register-company`, payload);
  }

  getCustomers(search = ''): Observable<Customer[]> {
    return this.http.get<Customer[]>(`${this.baseUrl}/customers`, { params: { search } });
  }

  createCustomer(payload: Partial<Customer>): Observable<Customer> {
    return this.http.post<Customer>(`${this.baseUrl}/customers`, payload);
  }

  createCustomerNote(customerId: string, body: string): Observable<{ id: string; customerId: string; body: string; createdAt: string }> {
    return this.http.post<{ id: string; customerId: string; body: string; createdAt: string }>(
      `${this.baseUrl}/customers/${customerId}/notes`,
      { body }
    );
  }

  scoreLead(customerId: string, notes: string): Observable<LeadScoreResult> {
    return this.http.post<LeadScoreResult>(`${this.baseUrl}/ai/lead-score`, { customerId, notes });
  }

  createCheckout(planCode: 'monthly' | 'annual'): Observable<{ url: string }> {
    return this.http.post<{ url: string }>(`${this.baseUrl}/billing/checkout`, {
      planCode,
      successUrl: `${window.location.origin}/billing/success`,
      cancelUrl: `${window.location.origin}/billing/cancel`
    });
  }

  getDashboardSummary(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(`${this.baseUrl}/dashboard/summary`);
  }

  sendTeamMessage(channel: string, body: string): Observable<TeamMessage> {
    return this.http.post<TeamMessage>(`${this.baseUrl}/collaboration/messages`, { channel, body });
  }

  createDocumentUploadTicket(fileName: string, contentType: string): Observable<DocumentUploadTicket> {
    return this.http.post<DocumentUploadTicket>(`${this.baseUrl}/documents/upload-ticket`, { fileName, contentType });
  }
}
