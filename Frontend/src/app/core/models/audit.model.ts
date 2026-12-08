export interface EmergencyAudit {
  at: string;
  doctorName: string;
  patientName: string;
  reason: string | null;
}