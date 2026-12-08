import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HospitalService } from '../../../core/services/hospital.service';
import { ConfirmService } from '../../../core/services/confirm.service';
import { ToastService } from '../../../core/services/toast.service';
import { Hospital } from '../../../core/models/hospital.model';

@Component({
  selector: 'app-hospital-list',
  imports: [ReactiveFormsModule],
  templateUrl: './hospital-list.html',
  styleUrl: './hospital-list.css',
})
export class HospitalList {
  private service = inject(HospitalService);
  private fb = inject(FormBuilder);
  private confirm = inject(ConfirmService);
  private toast = inject(ToastService);

  hospitals = signal<Hospital[]>([]);
  loading = signal(true);
  saving = signal(false);
  editingId = signal<string | null>(null);

  form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(200)]],
    city: ['', [Validators.required, Validators.maxLength(100)]],
    phone: ['', [Validators.maxLength(20)]],
  });

  constructor() {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.service.getAll().subscribe({
      next: (data) => {
        this.hospitals.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('تعذّر تحميل المستشفيات');
        this.loading.set(false);
      },
    });
  }

  edit(h: Hospital): void {
    this.editingId.set(h.id);
    this.form.setValue({ name: h.name, city: h.city, phone: h.phone ?? '' });
  }

  cancel(): void {
    this.editingId.set(null);
    this.form.reset();
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    const input = { ...raw, phone: raw.phone.trim() || null };
    const id = this.editingId();

    this.saving.set(true);

    const request = id ? this.service.update(id, input) : this.service.create(input);

    request.subscribe({
      next: () => {
        this.saving.set(false);
        this.toast.success(id ? 'تم تعديل المستشفى' : 'تمت إضافة المستشفى');
        this.cancel();
        this.load();
      },
      error: (err: HttpErrorResponse) => {
        this.saving.set(false);
        this.toast.error(err.error?.message ?? 'تعذّر الحفظ، راجع البيانات');
      },
    });
  }

  async remove(h: Hospital): Promise<void> {
    const ok = await this.confirm.ask({
      title: 'حذف مستشفى',
      message: `هل تريد حذف "${h.name}"؟`,
      confirmText: 'حذف',
      danger: true,
    });
    if (!ok) return;

    this.service.delete(h.id).subscribe({
      next: () => {
        this.toast.success('تم حذف المستشفى');
        this.load();
      },
      error: (err: HttpErrorResponse) =>
        this.toast.error(err.error?.message ?? 'تعذّر الحذف'),
    });
  }
}