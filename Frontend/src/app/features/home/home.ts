import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { DashboardService } from '../../core/services/dashboard.service';
import { Dashboard } from '../../core/models/dashboard.model';
import { ICON_PATHS, IconName, NAV_ITEMS, ROLE_LABELS } from '../../core/models/nav-item.model';

@Component({
  selector: 'app-home',
  imports: [RouterLink, DatePipe],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  private auth = inject(AuthService);
  private service = inject(DashboardService);

  data = signal<Dashboard | null>(null);
  loading = signal(true);
  error = signal<string | null>(null);

  name = computed(() => this.auth.user()?.fullName ?? '');
  roleLabel = computed(() => {
    const role = this.auth.role();
    return role ? ROLE_LABELS[role] : '';
  });

  // الإجراءات السريعة = عناصر القايمة (من غير الرئيسية) حسب الدور
  actions = computed(() => {
    const role = this.auth.role();
    return role
      ? NAV_ITEMS.filter((i) => i.path !== '/' && i.roles.includes(role))
      : [];
  });

  greeting = computed(() => {
    const h = new Date().getHours();
    return h < 12 ? 'صباح الخير' : h < 18 ? 'مساء الخير' : 'مساء النور';
  });

  today = new Date();

  constructor() {
    this.service.get().subscribe({
      next: (d) => {
        this.data.set(d);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('تعذّر تحميل البيانات');
        this.loading.set(false);
      },
    });
  }

  iconPath(name: IconName): string {
    return ICON_PATHS[name];
  }
}