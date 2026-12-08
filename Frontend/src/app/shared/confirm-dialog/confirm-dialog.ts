import { Component, inject } from '@angular/core';
import { ConfirmService } from '../../core/services/confirm.service';

@Component({
  selector: 'app-confirm-dialog',
  template: `
    @if (confirm.state(); as s) {
      <div class="overlay" (click)="confirm.answer(false)">
        <div class="dialog" role="dialog" aria-modal="true" (click)="$event.stopPropagation()">
          <h3>{{ s.title ?? 'تأكيد' }}</h3>
          <p>{{ s.message }}</p>
          <div class="buttons">
            <button type="button" class="btn btn-secondary" (click)="confirm.answer(false)">إلغاء</button>
            <button type="button" class="btn" [class.btn-danger]="s.danger" (click)="confirm.answer(true)">
              {{ s.confirmText ?? 'تأكيد' }}
            </button>
          </div>
        </div>
      </div>
    }
  `,
  styles: `
    .overlay {
      position: fixed; inset: 0; z-index: 90;
      background: rgba(15, 23, 42, 0.5);
      display: flex; align-items: center; justify-content: center; padding: 1rem;
    }
    .dialog {
      background: var(--surface); border-radius: var(--radius);
      padding: 1.5rem; width: 100%; max-width: 420px;
      box-shadow: 0 20px 50px rgba(0, 0, 0, 0.25);
    }
    h3 { margin-bottom: 0.5rem; }
    p { color: var(--muted); }
    .buttons { display: flex; gap: 0.6rem; justify-content: flex-end; margin-top: 1.2rem; }
  `,
})
export class ConfirmDialog {
  confirm = inject(ConfirmService);
}