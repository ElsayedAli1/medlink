import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateRecordRequest, MedicalRecord } from '../models/patient.model';

@Injectable({ providedIn: 'root' })
export class RecordService {
  private http = inject(HttpClient);

  create(nationalId: string, request: CreateRecordRequest): Observable<MedicalRecord> {
    return this.http.post<MedicalRecord>(
      `${environment.apiUrl}/patients/${nationalId}/records`,
      request
    );
  }

  uploadFile(recordId: string, file: File): Observable<MedicalRecord> {
    const body = new FormData();
    body.append('file', file);   // الاسم لازم "file" زي بارامتر الـ API
    return this.http.post<MedicalRecord>(
      `${environment.apiUrl}/records/${recordId}/file`,
      body
    );
  }
    downloadFile(recordId: string): Observable<Blob> {
    return this.http.get(`${environment.apiUrl}/records/${recordId}/file`, {
      responseType: 'blob',
    });
  }
}
