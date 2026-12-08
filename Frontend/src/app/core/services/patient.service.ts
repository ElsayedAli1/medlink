import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AccessLogEntry, EmergencySummary, FullProfile, PagedResult, Patient, RegisterPatientRequest,
} from '../models/patient.model';
@Injectable({ providedIn: 'root' })
export class PatientService {
  private http = inject(HttpClient);
  private url = `${environment.apiUrl}/patients`;

  getSummary(nationalId: string): Observable<EmergencySummary> {
    return this.http.get<EmergencySummary>(`${this.url}/${nationalId}/summary`);
  }

  emergencyAccess(nationalId: string, reason: string): Observable<FullProfile> {
    return this.http.post<FullProfile>(`${this.url}/${nationalId}/emergency-access`, { reason });
  }
    getMyProfile(): Observable<FullProfile> {
    return this.http.get<FullProfile>(`${this.url}/me`);
  }

  getMyAccessLog(page = 1, pageSize = 10): Observable<PagedResult<AccessLogEntry>> {
    return this.http.get<PagedResult<AccessLogEntry>>(
      `${this.url}/me/access-log`,
      { params: { page, pageSize } }
    );
  }

  downloadMyFile(recordId: string): Observable<Blob> {
    return this.http.get(`${this.url}/me/records/${recordId}/file`, { responseType: 'blob' });
  }
    register(request: RegisterPatientRequest): Observable<Patient> {
    return this.http.post<Patient>(`${this.url}/register`, request);
  }
}