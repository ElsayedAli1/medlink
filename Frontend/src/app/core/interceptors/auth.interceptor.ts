import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  // نحط التوكن لطلبات الـ API بتاعنا بس
  const isApiCall = req.url.startsWith(environment.apiUrl);
  const token = auth.token();

  const authReq =
    isApiCall && token
      ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
      : req;

  return next(authReq).pipe(
    catchError((err: HttpErrorResponse) => {
      // 401 على أي طلب غير الـ login = التوكن انتهى
      if (err.status === 401 && !req.url.endsWith('/auth/login') && auth.isLoggedIn()) {
        auth.logout();
        router.navigateByUrl('/login');
      }
      return throwError(() => err);
    })
  );
};