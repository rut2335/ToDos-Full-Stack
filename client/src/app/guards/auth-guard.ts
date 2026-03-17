import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  // אם יש טוקן ב-LocalStorage, המשתמש מורשה לעבור
  if (authService.getToken()) {
    return true;
  }

  // אם אין טוקן, נשלח אותו חזרה ללוגין
  router.navigate(['/login']);
  return false;
};