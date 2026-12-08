import { inject } from '@angular/core';
import { CanActivateFn, CanMatchFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { Role } from '../models/auth.model';

// لازم يكون مسجّل دخول
export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  return auth.isLoggedIn() ? true : router.createUrlTree(['/login']);
};

// لازم يكون دوره من المسموح (من data.roles في الـ route)
export const roleGuard: CanActivateFn = (route) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  const allowed = (route.data['roles'] as Role[] | undefined) ?? [];
  const role = auth.role();

  if (!auth.isLoggedIn()) return router.createUrlTree(['/login']);
   return role && allowed.includes(role) ? true : router.createUrlTree(['/forbidden']);};
   
   // بتسمح بمطابقة الـ route للزائر بس (مش مسجّل دخول)
export const guestMatch: CanMatchFn = () => !inject(AuthService).isLoggedIn();