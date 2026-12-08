import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ConfirmService } from '../../../core/services/confirm.service';
import { ToastService } from '../../../core/services/toast.service';
import { UserService } from '../../../core/services/user.service';
import { ROLE_LABELS } from '../../../core/models/nav-item.model';
import { Role } from '../../../core/models/auth.model';
import { UserDto } from '../../../core/models/user.model';

@Component({
  selector: 'app-staff-list',
  imports: [RouterLink],
  templateUrl: './staff-list.html',
  styleUrl: './staff-list.css',
})
export class StaffList {
  private users = inject(UserService);
  private auth = inject(AuthService);
  private confirm = inject(ConfirmService);
  private toast = inject(ToastService);

  staff = signal<UserDto[]>([]);
  loading = signal(true);
  busyId = signal<string | null>(null);

  isAdmin = computed(() => this.auth.role() === 'Admin');
  myId = computed(() => this.auth.user()?.userId);

  constructor() {
    this.load();
  }

  roleLabel(r: Role): string {
    return ROLE_LABELS[r];
  }

  load(): void {
    this.loading.set(true);
    this.users.getStaff().subscribe({
      next: (data) => {
        this.staff.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.toast.error('تعذّر تحميل الموظفين');
        this.loading.set(false);
      },
    });
  }

  async toggle(u: UserDto): Promise<void> {
    const disabling = u.isActive;

    const ok = await this.confirm.ask({
      title: disabling ? 'إيقاف حساب' : 'تفعيل حساب',
      message: disabling
        ? `هل تريد إيقاف حساب "${u.fullName}"؟ سيتم إخراجه من النظام فوراً ولن يستطيع الدخول.`
        : `هل تريد إعادة تفعيل حساب "${u.fullName}"؟`,
      confirmText: disabling ? 'إيقاف' : 'تفعيل',
      danger: disabling,
    });
    if (!ok) return;

    this.busyId.set(u.id);

    this.users.setActive(u.id, !u.isActive).subscribe({
      next: (updated) => {
        this.busyId.set(null);
        this.staff.update((list) => list.map((x) => (x.id === updated.id ? updated : x)));
        this.toast.success(updated.isActive ? 'تم تفعيل الحساب' : 'تم إيقاف الحساب');
      },
      error: (err: HttpErrorResponse) => {
        this.busyId.set(null);
        this.toast.error(err.error?.message ?? 'تعذّر تنفيذ العملية');
      },
    });
  }
}