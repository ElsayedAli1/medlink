import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { PatientService } from '../../../core/services/patient.service';
import { ToastService } from '../../../core/services/toast.service';
import { BLOOD_LABELS, BLOOD_TYPES, BloodType } from '../../../core/models/patient.model';

@Component({
  selector: 'app-patient-register',
  imports: [ReactiveFormsModule],
  templateUrl: './patient-register.html',
  styleUrl: './patient-register.css',
})
export class PatientRegister {
  private fb = inject(FormBuilder);
  private service = inject(PatientService);
  private toast = inject(ToastService);

  bloodTypes = BLOOD_TYPES;
  saving = signal(false);

  form = this.fb.nonNullable.group({
    nationalId: ['', [Validators.required, Validators.pattern(/^\d{14}$/)]],
    fullName: ['', [Validators.required, Validators.maxLength(200)]],
    email: ['', [Validators.required, Validators.email]],
    dateOfBirth: ['', [Validators.required]],
    bloodType: ['Unknown' as BloodType],
    chronicDiseases: [''],
    allergies: [''],
    currentMedications: [''],
    emergencyContactName: [''],
    emergencyContactPhone: [''],
  });

  bloodLabel(b: BloodType): string { return BLOOD_LABELS[b]; }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    const orNull = (s: string) => s.trim() || null;

    this.saving.set(true);

    this.service
      .register({
        nationalId: v.nationalId,
        fullName: v.fullName.trim(),
        email: v.email.trim(),
        dateOfBirth: v.dateOfBirth,
        bloodType: v.bloodType,
        chronicDiseases: orNull(v.chronicDiseases),
        allergies: orNull(v.allergies),
        currentMedications: orNull(v.currentMedications),
        emergencyContactName: orNull(v.emergencyContactName),
        emergencyContactPhone: orNull(v.emergencyContactPhone),
      })
      .subscribe({
        next: (p) => {
          this.saving.set(false);
          this.toast.success(`تم تسجيل ${p.fullName}، وتم إرسال كود التفعيل على إيميله`);
          this.form.reset({ bloodType: 'Unknown' });
        },
        error: (err: HttpErrorResponse) => {
          this.saving.set(false);
          this.toast.error(
            err.error?.message
            ?? (err.status === 400 ? 'راجع البيانات المدخلة'
              : err.status === 403 ? 'غير مسموح لك بهذه العملية'
              : 'تعذّر الاتصال بالخادم')
          );
        },
      });
  }
}