import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { PatientService } from '../../../core/services/patient.service';
import { RecordService } from '../../../core/services/record.service';
import { ToastService } from '../../../core/services/toast.service';
import { openBlob } from '../../../core/utils/file.util';
import {
  BLOOD_LABELS, BloodType, EmergencySummary, FullProfile,
  RECORD_BADGES, RECORD_LABELS, RecordType,
} from '../../../core/models/patient.model';

@Component({
  selector: 'app-patient-search',
  imports: [ReactiveFormsModule, DatePipe],
  templateUrl: './patient-search.html',
  styleUrl: './patient-search.css',
})
export class PatientSearch {
  private fb = inject(FormBuilder);
  private service = inject(PatientService);
  private records = inject(RecordService);
  private toast = inject(ToastService);

  summary = signal<EmergencySummary | null>(null);
  profile = signal<FullProfile | null>(null);
  searchedId = signal('');

  searching = signal(false);
  accessing = signal(false);
  downloadingId = signal<string | null>(null);

  searchForm = this.fb.nonNullable.group({
    nationalId: ['', [Validators.required, Validators.pattern(/^\d{14}$/)]],
  });

  emergencyForm = this.fb.nonNullable.group({
    reason: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(500)]],
  });

  blood(b: BloodType): string { return BLOOD_LABELS[b]; }
  recordLabel(t: RecordType): string { return RECORD_LABELS[t]; }
  recordBadge(t: RecordType): string { return RECORD_BADGES[t]; }

  search(): void {
    if (this.searchForm.invalid) {
      this.searchForm.markAllAsTouched();
      return;
    }

    const id = this.searchForm.getRawValue().nationalId;
    this.searching.set(true);
    this.summary.set(null);
    this.profile.set(null);
    this.emergencyForm.reset();

    this.service.getSummary(id).subscribe({
      next: (s) => {
        this.searching.set(false);
        this.summary.set(s);
        this.searchedId.set(id);
      },
      error: (err: HttpErrorResponse) => {
        this.searching.set(false);
        this.toast.error(
          err.status === 404 ? 'المريض غير موجود'
          : err.status === 403 ? 'غير مسموح لك بعرض بيانات المرضى'
          : 'تعذّر الاتصال بالخادم'
        );
      },
    });
  }

  openEmergency(): void {
    if (this.emergencyForm.invalid) {
      this.emergencyForm.markAllAsTouched();
      return;
    }

    this.accessing.set(true);

    this.service
      .emergencyAccess(this.searchedId(), this.emergencyForm.getRawValue().reason.trim())
      .subscribe({
        next: (p) => {
          this.accessing.set(false);
          this.profile.set(p);
          this.toast.info('تم تسجيل الدخول الطارئ باسمك في سجل المراجعة');
        },
        error: (err: HttpErrorResponse) => {
          this.accessing.set(false);
          this.toast.error(err.error?.message ?? 'تعذّر فتح الملف');
        },
      });
  }

  download(recordId: string): void {
    this.downloadingId.set(recordId);

    this.records.downloadFile(recordId).subscribe({
      next: (blob) => {
        this.downloadingId.set(null);
        openBlob(blob);
      },
      error: (err: HttpErrorResponse) => {
        this.downloadingId.set(null);
        this.toast.error(err.status === 404 ? 'الملف غير موجود' : 'تعذّر تحميل الملف');
      },
    });
  }
}