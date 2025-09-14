// auth.guard.ts
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { CanActivateFn } from '@angular/router';

export const authGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const accessToken = localStorage.getItem('access_token');
  const expireDate = localStorage.getItem('expire_date');
  const userInfo = localStorage.getItem('user_info');

  
  if (!accessToken || !expireDate) {
    router.navigate(['/login']);
    return false;
  }
  
  try {
    const expirationDate = new Date(expireDate);
    const currentDate = new Date();
    if (currentDate >= expirationDate) {
      localStorage.removeItem('access_token');
      localStorage.removeItem('expire_date');
      localStorage.removeItem('refresh_token');
      localStorage.removeItem('user_info');
      
      router.navigate(['/login']);
      return false;
    }

    if (userInfo) {
      try {
        const parsedUserInfo = JSON.parse(userInfo);
        if (!parsedUserInfo.userId || !parsedUserInfo.email) {
          throw new Error('data error');
        }
      } catch (userError) {
        router.navigate(['/login']);
        return false;
      }
    }
    
    return true;
    
  } catch (error) {

    localStorage.removeItem('access_token');
    localStorage.removeItem('expire_date');
    localStorage.removeItem('refresh_token');
    localStorage.removeItem('user_info');
    
    router.navigate(['/login']);
    return false;
  }
};
