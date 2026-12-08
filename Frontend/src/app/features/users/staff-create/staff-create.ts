import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { HospitalService } from '../../../core/services/hospital.service';
import { ToastService } from '../../../core/services/toast.service';
import { UserService } from '../../../core/services/user.service';
import { Hospital } from '../../../core/models/hospital.model';
import { Role } from '../../../core/models/auth.model';
import { ROLE_LABELS } from '../../../core/models/nav-item.model';

@Component({
  selector: 'app-staff-create',
  imports: [ReactiveFormsModule],
  templateUrl: './staff-create.html',
  styleUrl: './staff-create.css',
})
export class StaffCreate {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private hospitalService = inject(HospitalService);
  private userService = inject(UserService);
  private toast = inject(ToastService);

  isAdmin = computed(() => this.auth.role() === 'Admin');

  allowedRoles = computed<Role[]>(() =>
    this.isAdmin() ? ['HospitalAdmin'] : ['Doctor', 'Receptionist', 'Lab']
  );

  hospitals = signal<Hospital[]>([]);
  saving = signal(false);

  form = this.fb.nonNullable.group({
    nationalId: ['', [Validators.required, Validators.pattern(/^\d{14}$/)]],
    fullName: ['', [Validators.required, Validators.maxLength(200)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    role: ['' as Role | '', [Validators.required]],
    hospitalId: [''],
  });

  constructor() {
    if (this.isAdmin()) {
      this.hospitalService.getAll().subscribe((h) => this.hospitals.set(h));
    }
    this.form.controls.role.setValue(this.allowedRoles()[0]);
  }

  label(role: Role): string {
    return ROLE_LABELS[role];
  }

  submit(): void {
    if (this.isAdmin() && !this.form.controls.hospitalId.value) {
      this.toast.error('اختار المستشفى');
      return;
    }
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    this.saving.set(true);

    this.userService
      .createStaff({
        nationalId: v.nationalId,
        fullName: v.fullName.trim(),
        email: v.email.trim(),
        password: v.password,
        role: v.role as Role,
        hospitalId: this.isAdmin() ? v.hospitalId : null,
      })
      .subscribe({
        next: (user) => {
          this.saving.set(false);
          this.toast.success(`تم إنشاء حساب ${user.fullName} (${this.label(user.role)})`);
          this.form.reset({ role: this.allowedRoles()[0] });
        },
        error: (err: HttpErrorResponse) => {
          this.saving.set(false);
          this.toast.error(this.readError(err));
        },
      });
  }

  private readError(err: HttpErrorResponse): string {
    if (err.error?.message) return err.error.message;
    if (err.status === 400) return 'راجع البيانات (الباسورد لازم 8 حروف فيها حرف كبير ورقم ورمز)';
    if (err.status === 403) return 'غير مسموح لك بهذه العملية';
    return 'تعذّر الاتصال بالخادم';
  }
}