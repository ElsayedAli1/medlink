import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink],
  template: `
    <div class="error-page">
      <div class="code">404</div>
      <h2>الصفحة غير موجودة</h2>
      <p class="muted">الرابط اللي كتبته مش صحيح أو الصفحة اتنقلت.</p>
      <a routerLink="/" class="btn">الرجوع للرئيسية</a>
    </div>
  `,
  styles: `
    .error-page {
      min-height: 60vh; display: flex; flex-direction: column;
      align-items: center; justify-content: center; text-align: center; gap: 0.4rem;
    }
    .code { font-size: 5rem; font-weight: 700; color: var(--primary); line-height: 1; }
    .btn { margin-top: 1rem; }
  `,
})
export class NotFound {}