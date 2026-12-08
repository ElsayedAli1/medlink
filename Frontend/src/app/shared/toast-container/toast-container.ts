import { Component, inject } from '@angular/core';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-toast-container',
  template: `
    <div class="toasts" aria-live="polite">
      @for (t of toasts.toasts(); track t.id) {
        <div class="toast" [class]="'toast ' + t.type" role="alert">
          <span>{{ t.message }}</span>
          <button type="button" (click)="toasts.dismiss(t.id)" aria-label="إغلاق">×</button>
        </div>
      }
    </div>
  `,
  styles: `
    .toasts {
      position: fixed; bottom: 1rem; left: 1rem; z-index: 100;
      display: flex; flex-direction: column; gap: 0.5rem;
      max-width: min(380px, calc(100vw - 2rem));
    }
    .toast {
      display: flex; align-items: center; justify-content: space-between; gap: 0.8rem;
      padding: 0.8rem 1rem; border-radius: var(--radius-sm);
      box-shadow: 0 6px 20px rgba(0, 0, 0, 0.15);
      font-weight: 600; background: #fff;
      border-right: 5px solid var(--primary);
      animation: slide 0.2s ease;
    }
    .toast.success { background: var(--success-soft); color: var(--success); border-right-color: var(--success); }
    .toast.error { background: var(--danger-soft); color: #991b1b; border-right-color: var(--danger); }
    .toast.info { background: var(--info-soft); color: var(--info); border-right-color: var(--info); }
    .toast button {
      background: transparent; border: 0; font-size: 1.3rem; line-height: 1;
      cursor: pointer; color: inherit; padding: 0;
    }
    @keyframes slide { from { opacity: 0; transform: translateY(10px); } to { opacity: 1; transform: none; } }
  `,
})
export class ToastContainer {
  toasts = inject(ToastService);
}