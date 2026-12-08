import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { AuditService } from '../../../core/services/audit.service';
import { ToastService } from '../../../core/services/toast.service';
import { EmergencyAudit } from '../../../core/models/audit.model';

@Component({
  selector: 'app-emergency-audit',
  imports: [DatePipe],
  templateUrl: './emergency-audit.html',
  styleUrl: './emergency-audit.css',
})
export class EmergencyAuditPage {
  private service = inject(AuditService);
  private toast = inject(ToastService);

  items = signal<EmergencyAudit[]>([]);
  page = signal(1);
  totalPages = signal(1);
  totalCount = signal(0);
  loading = signal(true);

  constructor() {
    this.load(1);
  }

  load(page: number): void {
    this.loading.set(true);
    this.service.getEmergencies(page, 10).subscribe({
      next: (r) => {
        this.items.set(r.items);
        this.page.set(r.page);
        this.totalPages.set(Math.max(r.totalPages, 1));
        this.totalCount.set(r.totalCount);
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('تعذّر تحميل السجل');
        this.loading.set(false);
      },
    });
  }
}