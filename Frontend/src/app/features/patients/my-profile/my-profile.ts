import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { PatientService } from '../../../core/services/patient.service';
import { ToastService } from '../../../core/services/toast.service';
import { openBlob } from '../../../core/utils/file.util';
import {
  AccessLogEntry, BLOOD_LABELS, BloodType, FullProfile,
  RECORD_BADGES, RECORD_LABELS, RecordType,
} from '../../../core/models/patient.model';

@Component({
  selector: 'app-my-profile',
  imports: [DatePipe],
  templateUrl: './my-profile.html',
  styleUrl: './my-profile.css',
})
export class MyProfile {
  private service = inject(PatientService);
  private toast = inject(ToastService);

  profile = signal<FullProfile | null>(null);
  logs = signal<AccessLogEntry[]>([]);
  page = signal(1);
  totalPages = signal(1);

  loading = signal(true);
  logLoading = signal(false);
  downloadingId = signal<string | null>(null);

  constructor() {
    this.service.getMyProfile().subscribe({
      next: (p) => {
        this.profile.set(p);
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('تعذّر تحميل ملفك');
        this.loading.set(false);
      },
    });
    this.loadLogs(1);
  }

  blood(b: BloodType): string { return BLOOD_LABELS[b]; }
  recordLabel(t: RecordType): string { return RECORD_LABELS[t]; }
  recordBadge(t: RecordType): string { return RECORD_BADGES[t]; }

  loadLogs(page: number): void {
    this.logLoading.set(true);
    this.service.getMyAccessLog(page, 10).subscribe({
      next: (r) => {
        this.logs.set(r.items);
        this.page.set(r.page);
        this.totalPages.set(Math.max(r.totalPages, 1));
        this.logLoading.set(false);
      },
      error: () => {
        this.toast.error('تعذّر تحميل سجل الدخول');
        this.logLoading.set(false);
      },
    });
  }

  download(recordId: string): void {
    this.downloadingId.set(recordId);
    this.service.downloadMyFile(recordId).subscribe({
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