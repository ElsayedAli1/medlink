import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { EmergencyAudit } from '../models/audit.model';
import { PagedResult } from '../models/patient.model';

@Injectable({ providedIn: 'root' })
export class AuditService {
  private http = inject(HttpClient);

  getEmergencies(page = 1, pageSize = 10): Observable<PagedResult<EmergencyAudit>> {
    return this.http.get<PagedResult<EmergencyAudit>>(
      `${environment.apiUrl}/audit/emergency`,
      { params: { page, pageSize } }
    );
  }
}