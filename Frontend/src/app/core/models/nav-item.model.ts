import { Role } from './auth.model';

export type IconName =
  | 'home' | 'hospital' | 'users' | 'userPlus' | 'search' | 'filePlus' | 'heart' | 'list' | 'shield'| 'key';
export interface NavItem {
  label: string;
  path: string;
  icon: IconName;
  roles: Role[];
}

export const NAV_ITEMS: NavItem[] = [
  { label: 'الرئيسية', path: '/', icon: 'home',
    roles: ['Patient', 'Doctor', 'Receptionist', 'Lab', 'HospitalAdmin', 'Admin'] },

  { label: 'المستشفيات', path: '/hospitals', icon: 'hospital', roles: ['Admin'] },
  { label: 'إضافة موظف', path: '/staff/new', icon: 'users', roles: ['Admin', 'HospitalAdmin'] },
  { label: 'الموظفون', path: '/staff', icon: 'list', roles: ['Admin', 'HospitalAdmin'] },

  { label: 'تسجيل مريض', path: '/patients/new', icon: 'userPlus',
    roles: ['Doctor', 'HospitalAdmin', 'Receptionist'] },
  { label: 'بحث عن مريض', path: '/patients/search', icon: 'search', roles: ['Doctor'] },
  { label: 'إضافة سجل طبي', path: '/records/new', icon: 'filePlus', roles: ['Doctor', 'Lab'] },
  { label: 'ملفي الطبي', path: '/my-profile', icon: 'heart', roles: ['Patient'] },
    { label: 'مراجعة الطوارئ', path: '/audit', icon: 'shield', roles: ['HospitalAdmin'] },
  { label: 'تغيير كلمة السر', path: '/change-password', icon: 'key',
    roles: ['Patient', 'Doctor', 'Receptionist', 'Lab', 'HospitalAdmin', 'Admin'] },

];

// مسارات الأيقونات (SVG بخط خارجي)
export const ICON_PATHS: Record<IconName, string> = {
  home: 'M3 11l9-8 9 8v10a1 1 0 0 1-1 1h-5v-7H9v7H4a1 1 0 0 1-1-1z',
  hospital: 'M3 21h18M5 21V7l7-4 7 4v14M9 9h1M14 9h1M9 13h1M14 13h1M10 21v-4h4v4',
  users: 'M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2M9 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM23 21v-2a4 4 0 0 0-3-3.9M16 3.1a4 4 0 0 1 0 7.8',
  userPlus: 'M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2M9 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM19 8v6M22 11h-6',
  search: 'M11 19a8 8 0 1 0 0-16 8 8 0 0 0 0 16zM21 21l-4.3-4.3',
  filePlus: 'M14 3H6a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9zM14 3v6h6M12 12v6M9 15h6',
  heart: 'M20.8 4.6a5.5 5.5 0 0 0-7.8 0L12 5.7l-1-1.1a5.5 5.5 0 0 0-7.8 7.8l1 1.1L12 21l7.8-7.5 1-1.1a5.5 5.5 0 0 0 0-7.8z',
    shield: 'M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z', 
  list: 'M8 6h13M8 12h13M8 18h13M3 6h.01M3 12h.01M3 18h.01',
  key: 'M21 2l-2 2m-7.6 7.6a5.5 5.5 0 1 1-7.8 7.8 5.5 5.5 0 0 1 7.8-7.8zm0 0L15.5 7.5m0 0l3 3L22 7l-3-3m-3.5 3.5L19 4',


};

export const ROLE_LABELS: Record<Role, string> = {
  Patient: 'مريض',
  Doctor: 'دكتور',
  Receptionist: 'موظف استقبال',
  Lab: 'معمل / أشعة',
  HospitalAdmin: 'مدير مستشفى',
  Admin: 'مدير النظام',
};