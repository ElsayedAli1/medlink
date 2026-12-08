import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Hospital, HospitalInput } from '../models/hospital.model';

@Injectable({ providedIn: 'root' })
export class HospitalService {
  private http = inject(HttpClient);
  private url = `${environment.apiUrl}/hospitals`;

  getAll(): Observable<Hospital[]> {
    return this.http.get<Hospital[]>(this.url);
  }

  create(input: HospitalInput): Observable<Hospital> {
    return this.http.post<Hospital>(this.url, input);
  }

  update(id: string, input: HospitalInput): Observable<Hospital> {
    return this.http.put<Hospital>(`${this.url}/${id}`, input);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}