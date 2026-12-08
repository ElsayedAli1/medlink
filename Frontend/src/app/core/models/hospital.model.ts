export interface Hospital {
  id: string;
  name: string;
  city: string;
  phone: string | null;
}

export interface HospitalInput {
  name: string;
  city: string;
  phone: string | null;
}