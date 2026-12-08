import { Role } from './auth.model';

export interface CreateStaffRequest {
  nationalId: string;
  fullName: string;
  email: string;
  password: string;
  role: Role;
  hospitalId?: string | null;
}
export interface UserDto {
  id: string;
  nationalId: string;
  fullName: string;
  email: string;
  role: Role;
  hospitalId: string | null;
  hospitalName: string | null;
  isActive: boolean;
}