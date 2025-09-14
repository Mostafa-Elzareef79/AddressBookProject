import { inject } from '@angular/core';
import { Router, CanActivateFn } from '@angular/router';

export const loginGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  debugger
  const token = localStorage.getItem('access_token');
  const expireDate = localStorage.getItem('expire_date');

  if (token && expireDate) {
    const expirationDate = new Date(expireDate);
    const currentDate = new Date();
    if (currentDate < expirationDate) {
      router.navigate(['/home']);
      return false;
    }
  }

  return true; 
};
