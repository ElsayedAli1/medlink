export type BloodType =
  | 'Unknown' | 'APositive' | 'ANegative' | 'BPositive' | 'BNegative'
  | 'ABPositive' | 'ABNegative' | 'OPositive' | 'ONegative';

export type RecordType =
  | 'LabTest' | 'Radiology' | 'ECG' | 'Prescription' | 'Surgery' | 'Diagnosis';

export interface EmergencySummary {
  patientId: string;
  fullName: string;
  dateOfBirth: string;
  bloodType: BloodType;
  chronicDiseases: string | null;
  allergies: string | null;
  currentMedications: string | null;
  emergencyContactName: string | null;
  emergencyContactPhone: string | null;
}

export interface MedicalRecord {
  id: string;
  type: RecordType;
  title: string;
  notes: string | null;
  hasFile: boolean;
  hospitalId: string;
  hospitalName: string;
  createdAt: string;
}

export interface FullProfile {
  summary: EmergencySummary;
  records: MedicalRecord[];
}

export const BLOOD_LABELS: Record<BloodType, string> = {
  Unknown: 'غير معروف',
  APositive: 'A+', ANegative: 'A-',
  BPositive: 'B+', BNegative: 'B-',
  ABPositive: 'AB+', ABNegative: 'AB-',
  OPositive: 'O+', ONegative: 'O-',
};

export const RECORD_LABELS: Record<RecordType, string> = {
  LabTest: 'تحليل',
  Radiology: 'أشعة',
  ECG: 'رسم قلب',
  Prescription: 'وصفة',
  Surgery: 'عملية',
  Diagnosis: 'تشخيص',
};
export interface CreateRecordRequest {
  type: RecordType;
  title: string;
  notes: string | null;
}

export const ALL_RECORD_TYPES: RecordType[] = [
  'Diagnosis', 'Prescription', 'Surgery', 'LabTest', 'Radiology', 'ECG',
];

export const LAB_RECORD_TYPES: RecordType[] = ['LabTest', 'Radiology', 'ECG'];
export type AccessType = 'Normal' | 'Emergency';

export interface AccessLogEntry {
  accessedAt: string;
  accessedByName: string;
  hospitalName: string | null;
  accessType: AccessType;
  reason: string | null;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}
export interface RegisterPatientRequest {
  nationalId: string;
  fullName: string;
  email: string;
  dateOfBirth: string;
  bloodType: BloodType;
  chronicDiseases: string | null;
  allergies: string | null;
  currentMedications: string | null;
  emergencyContactName: string | null;
  emergencyContactPhone: string | null;
}

export interface Patient {
  id: string;
  nationalId: string;
  fullName: string;
  dateOfBirth: string;
  bloodType: BloodType;
}

export const BLOOD_TYPES: BloodType[] = [
  'Unknown', 'APositive', 'ANegative', 'BPositive', 'BNegative',
  'ABPositive', 'ABNegative', 'OPositive', 'ONegative',
];
export const RECORD_BADGES: Record<RecordType, string> = {
  LabTest: 'badge-blue',
  Radiology: 'badge-amber',
  ECG: 'badge-red',
  Prescription: 'badge-green',
  Surgery: 'badge-red',
  Diagnosis: 'badge-gray',
};