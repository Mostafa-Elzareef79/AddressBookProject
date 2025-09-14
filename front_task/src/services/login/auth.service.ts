import { Injectable, Injector } from '@angular/core';
import { BaseAPIService, GeneralResponse } from '../../shared/BaseAPIService';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { AccessTokenResponse, checkLoginResponse, loginModel, loginResponse, registerModel } from '../../interfaces/auth';
import { Constants } from '../../Constants';
import { catchError } from 'rxjs/internal/operators/catchError';
import { map, Observable, of } from 'rxjs';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class AuthService extends BaseAPIService{
   constructor(injector: Injector,private router:Router) { 
    super( injector);
  }
  
  login(body: loginModel){
    return this.post<GeneralResponse<loginResponse>>(`${Constants.LOGIN_API_URL}`,body) ;
  }
    register(body: registerModel){
    return this.post<GeneralResponse<number>>(`${Constants.REGISTER_API_URL}`,body) ;
  }

  refreshToken() {
    const refresh = localStorage.getItem('refresh_token');
    if (!refresh) throw new Error('No refresh token found');

    const payload = { RefreshToken: refresh };

    return this.post<GeneralResponse<AccessTokenResponse>>(
      `${Constants.REFRESHTOKEN_LOGIN_API_URL}`,
      payload
    ).pipe(
      map(res => {
        if (!res.succeeded) throw new Error('Refresh failed');
        localStorage.setItem('access_token', res.data.accessToken);
        localStorage.setItem('refresh_token', res.data.refreshToken);
        localStorage.setItem('expire_date', (new Date(res.data.ExpireDate)).toString());
        return res.data;
      })
    );
  }

  logout(): Observable<any> {

    return this.post(`${Constants.LOGOUT_API_URL}`, { }).pipe(
      map(res => {
        localStorage.removeItem('access_token');
        localStorage.removeItem('refresh_token');
        localStorage.removeItem('expire_date');
        localStorage.removeItem('user_info');
        this.router.navigate(['/login']);

        return res;
      })
    );
  }

}
