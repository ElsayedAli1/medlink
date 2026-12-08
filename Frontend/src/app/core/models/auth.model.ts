export type Role =
  | 'Patient'
  | 'Doctor'
  | 'Receptionist'
  | 'Lab'
  | 'HospitalAdmin'
  | 'Admin';

export interface LoginRequest {
  nationalId: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  userId: string;
  fullName: string;
  role: Role;
}
export interface ActivateRequest {
  nationalId: string;
  token: string;
  newPassword: string;
}
export interface ResetPasswordRequest {
  nationalId: string;
  token: string;
  newPassword: string;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}