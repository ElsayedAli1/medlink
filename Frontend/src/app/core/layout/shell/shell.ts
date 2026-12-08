import { Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ICON_PATHS, IconName, NAV_ITEMS, ROLE_LABELS } from '../../models/nav-item.model';

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './shell.html',
  styleUrl: './shell.css',
})
export class Shell {
  auth = inject(AuthService);
  private router = inject(Router);

  menuOpen = signal(false);

  menu = computed(() => {
    const role = this.auth.role();
    return role ? NAV_ITEMS.filter((i) => i.roles.includes(role)) : [];
  });

  initial = computed(() => this.auth.user()?.fullName?.trim().charAt(0) ?? '?');

  roleLabel = computed(() => {
    const role = this.auth.role();
    return role ? ROLE_LABELS[role] : '';
  });

  iconPath(name: IconName): string {
    return ICON_PATHS[name];
  }

  toggleMenu(): void {
    this.menuOpen.update((v) => !v);
  }

  closeMenu(): void {
    this.menuOpen.set(false);
  }

  logout(): void {
    this.auth.logout();
    this.router.navigateByUrl('/login');
  }
}