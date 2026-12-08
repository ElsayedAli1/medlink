import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateStaffRequest, UserDto } from '../models/user.model';

@Injectable({ providedIn: 'root' })
export class UserService {
  private http = inject(HttpClient);

  createStaff(request: CreateStaffRequest): Observable<UserDto> {
    return this.http.post<UserDto>(`${environment.apiUrl}/users/staff`, request);
  }
    getStaff(): Observable<UserDto[]> {
    return this.http.get<UserDto[]>(`${environment.apiUrl}/users/staff`);
  }

  setActive(id: string, isActive: boolean): Observable<UserDto> {
    return this.http.put<UserDto>(`${environment.apiUrl}/users/${id}/active`, { isActive });
  }
}
