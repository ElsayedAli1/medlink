import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { Activate } from './features/auth/activate/activate';
import { Home } from './features/home/home';
import { Shell } from './core/layout/shell/shell';
import { HospitalList } from './features/hospitals/hospital-list/hospital-list';
import { StaffCreate } from './features/users/staff-create/staff-create';
import { PatientSearch } from './features/patients/patient-search/patient-search';
import { PatientRegister } from './features/patients/patient-register/patient-register';
import { MyProfile } from './features/patients/my-profile/my-profile';
import { RecordCreate } from './features/records/record-create/record-create';
import { NotFound } from './features/errors/not-found';
import { Forbidden } from './features/errors/forbidden';

import { StaffList } from './features/users/staff-list/staff-list';
import { EmergencyAuditPage } from './features/audit/emergency-audit/emergency-audit';
import { ResetPassword } from './features/auth/reset-password/reset-password';
import { ChangePassword } from './features/auth/change-password/change-password';
import { Landing } from './features/landing/landing';
import { authGuard, guestMatch, roleGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'activate', component: Activate },
    { path: 'reset-password', component: ResetPassword },
      { path: '', pathMatch: 'full', component: Landing, canMatch: [guestMatch] },
  {
    path: '',
    component: Shell,
    canActivate: [authGuard],
    children: [
      { path: '', component: Home },
      { path: 'forbidden', component: Forbidden },
      {
        path: 'hospitals',
        component: HospitalList,
        canActivate: [roleGuard],
        data: { roles: ['Admin'] },
      },
      {
        path: 'staff/new',
        component: StaffCreate,
        canActivate: [roleGuard],
        data: { roles: ['Admin', 'HospitalAdmin'] },
      },
      {
        path: 'patients/new',
        component: PatientRegister,
        canActivate: [roleGuard],
        data: { roles: ['Doctor', 'HospitalAdmin', 'Receptionist'] },
      },
      {
        path: 'patients/search',
        component: PatientSearch,
        canActivate: [roleGuard],
        data: { roles: ['Doctor'] },
      },
      {
        path: 'records/new',
        component: RecordCreate,
        canActivate: [roleGuard],
        data: { roles: ['Doctor', 'Lab'] },
      },
      {
        path: 'my-profile',
        component: MyProfile,
        canActivate: [roleGuard],
        data: { roles: ['Patient'] },
      },
            {
        path: 'staff',
        component: StaffList,
        canActivate: [roleGuard],
        data: { roles: ['Admin', 'HospitalAdmin'] },
      },
            {
        path: 'audit',
        component: EmergencyAuditPage,
        canActivate: [roleGuard],
        data: { roles: ['HospitalAdmin'] },
      },
            { path: 'change-password', component: ChangePassword },
    ],
  },
  { path: '**', component: NotFound },
];