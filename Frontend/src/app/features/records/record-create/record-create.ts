import { HttpErrorResponse } from '@angular/common/http';
import { Component, ElementRef, computed, inject, signal, viewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { RecordService } from '../../../core/services/record.service';
import { ToastService } from '../../../core/services/toast.service';
import {
  ALL_RECORD_TYPES, LAB_RECORD_TYPES, RECORD_LABELS, RecordType,
} from '../../../core/models/patient.model';

const MAX_SIZE = 10 * 1024 * 1024;
const ALLOWED_EXT = ['.pdf', '.jpg', '.jpeg', '.png'];

@Component({
  selector: 'app-record-create',
  imports: [ReactiveFormsModule],
  templateUrl: './record-create.html',
  styleUrl: './record-create.css',
})
export class RecordCreate {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private records = inject(RecordService);
  private toast = inject(ToastService);

  fileInput = viewChild<ElementRef<HTMLInputElement>>('fileInput');

  types = computed<RecordType[]>(() =>
    this.auth.role() === 'Lab' ? LAB_RECORD_TYPES : ALL_RECORD_TYPES
  );

  file = signal<File | null>(null);
  saving = signal(false);

  form = this.fb.nonNullable.group({
    nationalId: ['', [Validators.required, Validators.pattern(/^\d{14}$/)]],
    type: ['' as RecordType | '', [Validators.required]],
    title: ['', [Validators.required, Validators.maxLength(200)]],
    notes: ['', [Validators.maxLength(2000)]],
  });

  constructor() {
    this.form.controls.type.setValue(this.types()[0]);
  }

  label(t: RecordType): string {
    return RECORD_LABELS[t];
  }

  onFile(event: Event): void {
    const input = event.target as HTMLInputElement;
    const f = input.files?.[0] ?? null;

    if (!f) {
      this.file.set(null);
      return;
    }

    const ext = f.name.substring(f.name.lastIndexOf('.')).toLowerCase();
    if (!ALLOWED_EXT.includes(ext)) {
      this.toast.error('المسموح: PDF أو JPG أو PNG فقط');
      this.clearFile();
      return;
    }
    if (f.size > MAX_SIZE) {
      this.toast.error('الحد الأقصى لحجم الملف 10 ميجا');
      this.clearFile();
      return;
    }
    this.file.set(f);
  }

  private clearFile(): void {
    this.file.set(null);
    const el = this.fileInput()?.nativeElement;
    if (el) el.value = '';
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    const file = this.file();

    this.saving.set(true);

    this.records
      .create(v.nationalId, {
        type: v.type as RecordType,
        title: v.title.trim(),
        notes: v.notes.trim() || null,
      })
      .subscribe({
        next: (record) => {
          if (!file) {
            this.finish('تم حفظ السجل بنجاح');
            return;
          }

          this.records.uploadFile(record.id, file).subscribe({
            next: () => this.finish('تم حفظ السجل ورفع الملف بنجاح'),
            error: (err: HttpErrorResponse) => {
              this.saving.set(false);
              this.toast.error('تم حفظ السجل لكن رفع الملف فشل: ' + this.readError(err));
            },
          });
        },
        error: (err: HttpErrorResponse) => {
          this.saving.set(false);
          this.toast.error(this.readError(err));
        },
      });
  }

  private finish(message: string): void {
    this.saving.set(false);
    this.toast.success(message);
    this.form.reset({ type: this.types()[0] });
    this.clearFile();
  }

  private readError(err: HttpErrorResponse): string {
    if (err.error?.message) return err.error.message;
    if (err.status === 404) return 'المريض غير موجود';
    if (err.status === 403) return 'غير مسموح لك بهذه العملية';
    if (err.status === 400) return 'راجع البيانات المدخلة';
    return 'تعذّر الاتصال بالخادم';
  }
}