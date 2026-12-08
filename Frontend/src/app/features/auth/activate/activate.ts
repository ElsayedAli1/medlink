import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';

function passwordsMatch(group: AbstractControl): ValidationErrors | null {
  const p = group.get('newPassword')?.value;
  const c = group.get('confirm')?.value;
  return p && c && p !== c ? { mismatch: true } : null;
}

@Component({
  selector: 'app-activate',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './activate.html',
  styleUrl: './activate.css',
})
export class Activate {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);
  private toast = inject(ToastService);

  saving = signal(false);
  resending = signal(false);

  form = this.fb.nonNullable.group(
    {
      nationalId: ['', [Validators.required, Validators.pattern(/^\d{14}$/)]],
      token: ['', [Validators.required]],
      newPassword: ['', [Validators.required, Validators.minLength(8)]],
      confirm: ['', [Validators.required]],
    },
    { validators: passwordsMatch }
  );

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    this.saving.set(true);

    this.auth
      .activate({
        nationalId: v.nationalId,
        token: v.token.replace(/\s+/g, ''),
        newPassword: v.newPassword,
      })
      .subscribe({
        next: () => {
          this.saving.set(false);
          this.toast.success('تم تفعيل حسابك، سجّل دخولك الآن');
          this.router.navigateByUrl('/login');
        },
        error: (err: HttpErrorResponse) => {
          this.saving.set(false);
          this.toast.error(err.error?.message ?? 'تعذّر تفعيل الحساب');
        },
      });
  }

  resend(): void {
    const ctrl = this.form.controls.nationalId;
    if (ctrl.invalid) {
      ctrl.markAsTouched();
      this.toast.error('اكتب الرقم القومي الأول');
      return;
    }

    this.resending.set(true);

    this.auth.resendActivation(ctrl.value).subscribe({
      next: (r) => {
        this.resending.set(false);
        this.toast.info(r.message);
      },
      error: () => {
        this.resending.set(false);
        this.toast.error('تعذّر الإرسال، حاول مرة أخرى');
      },
    });
  }
}