import { Injectable } from '@angular/core';
import { HttpEvent, HttpHandler, HttpInterceptor, HttpRequest, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, switchMap } from 'rxjs/operators';
import { Router } from '@angular/router';
import { AuthService } from '../../services/login/auth.service';
import { AccessTokenResponse } from '../../interfaces/auth';
import { Constants } from '../../Constants';

@Injectable()
export class TokenInterceptor implements HttpInterceptor {
  constructor(private authService: AuthService, private router: Router) {}

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    const excludedUrls = [Constants.LOGIN_API_URL];
    const isExcluded = excludedUrls.some(url => req.url.includes(url));

    if (isExcluded) {
      return next.handle(req);
    }

    const token = localStorage.getItem("access_token");
    let userId: string | null = null;

    const userInfoString = localStorage.getItem("user_info");
    if (userInfoString) {
      try {
        const userInfo = JSON.parse(userInfoString);
        userId = userInfo.userId;
      } catch (e) {
        console.error("Failed to parse user_info from localStorage", e);
      }
    }

    let clonedReq = req;
    if (token && userId) {
      clonedReq = req.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`,
          'X-User-Id': userId
        }
      });
    }

    return next.handle(clonedReq).pipe(
      catchError((err: HttpErrorResponse) => {
        if (err.status === 401) {
          return this.authService.refreshToken().pipe(
            switchMap((data: AccessTokenResponse) => {
              localStorage.setItem('access_token', data.accessToken);

              const newReq = req.clone({
                setHeaders: {
                  Authorization: `Bearer ${data.accessToken}`,
                  'X-User-Id': userId ?? ''
                }
              });
              return next.handle(newReq).pipe(
                catchError((secondErr: HttpErrorResponse) => {
                  if (secondErr.status === 401) {
                    this.router.navigate(['/login']);
                  }
                  return throwError(() => secondErr);
                })
              );
            }),
            catchError(() => {
              this.router.navigate(['/login']);
              return throwError(() => err);
            })
          );
        }
        return throwError(() => err);
      })
    );
  }
}
