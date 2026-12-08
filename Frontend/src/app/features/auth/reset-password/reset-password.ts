import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';
import { passwordsMatch } from '../../../core/utils/validators';

@Component({
  selector: 'app-reset-password',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './reset-password.html',
  styleUrl: './reset-password.css',
})
export class ResetPassword {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);
  private toast = inject(ToastService);

  sending = signal(false);
  saving = signal(false);

  form = this.fb.nonNullable.group(
    {
      nationalId: ['', [Validators.required, Validators.pattern(/^\d{14}$/)]],
      token: ['', [Validators.required]],
      newPassword: ['', [Validators.required, Validators.minLength(8)]],
      confirm: ['', [Validators.required]],
    },
    { validators: passwordsMatch }
  );

  sendCode(): void {
    const ctrl = this.form.controls.nationalId;
    if (ctrl.invalid) {
      ctrl.markAsTouched();
      this.toast.error('اكتب الرقم القومي الأول (14 رقم)');
      return;
    }

    this.sending.set(true);

    this.auth.forgotPassword(ctrl.value).subscribe({
      next: (r) => {
        this.sending.set(false);
        this.toast.info(r.message);
      },
      error: () => {
        this.sending.set(false);
        this.toast.error('تعذّر الإرسال، حاول مرة أخرى');
      },
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    this.saving.set(true);

    this.auth
      .resetPassword({
        nationalId: v.nationalId,
        token: v.token.replace(/\s+/g, ''),
        newPassword: v.newPassword,
      })
      .subscribe({
        next: (r) => {
          this.saving.set(false);
          this.toast.success(r.message);
          this.router.navigateByUrl('/login');
        },
        error: (err: HttpErrorResponse) => {
          this.saving.set(false);
          this.toast.error(err.error?.message ?? 'تعذّر تغيير كلمة السر');
        },
      });
  }
}