import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-forbidden',
  imports: [RouterLink],
  template: `
    <div class="error-page">
      <div class="code">403</div>
      <h2>غير مسموح لك بفتح هذه الصفحة</h2>
      <p class="muted">صلاحيات حسابك لا تسمح بالوصول لهذه الشاشة.</p>
      <a routerLink="/" class="btn">الرجوع للرئيسية</a>
    </div>
  `,
  styles: `
    .error-page {
      min-height: 60vh; display: flex; flex-direction: column;
      align-items: center; justify-content: center; text-align: center; gap: 0.4rem;
    }
    .code { font-size: 5rem; font-weight: 700; color: var(--danger); line-height: 1; }
    .btn { margin-top: 1rem; }
  `,
})
export class Forbidden {}