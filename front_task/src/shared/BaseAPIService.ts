import { HttpClient, HttpErrorResponse } from "@angular/common/http";
import { Observable, shareReplay } from "rxjs";
import { Injectable, Injector } from '@angular/core';
import { LoaderService } from "../services/common-services/loader.services";
import { ToastrService } from 'ngx-toastr'; // مكتبة مشهورة للتوستر


class Observer {
  next!: Function;
  error!: Function;
  complete!: Function;
}

export interface GeneralResponse<T> {
  data: T;
  errors: string[];
  message: string;
  succeeded: boolean;
  statusCode: number;
}

@Injectable({
  providedIn: 'root',
})
export class BaseAPIService {
  protected http: HttpClient;
  protected loader: LoaderService;
  protected toastr: ToastrService;

  constructor(injector: Injector) {
    this.http = injector.get(HttpClient);
    this.loader = injector.get(LoaderService);
    this.toastr = injector.get(ToastrService);
  }

  private wrapRequest<T>(obs: Observable<GeneralResponse<T>>): Observable<T> {
  this.loader.show(); 
  return new Observable((observer: Observer) => {
    obs.subscribe({
      next: (res) => {
        if (res.message) {
          if (res.statusCode >= 200 && res.statusCode < 300 ) {
            
            this.toastr.success(res.message);
          } else {
            this.toastr.error(res.message);    
          }
        }

        observer.next(res);
        observer.complete();
        this.loader.hide(); 
      },
      error: (error: any) => {
        debugger
        let errorMessage = 'Unexpected error happened';

        if (error?.error) {
          const err = error.error;

          if (typeof err === 'string') {
            errorMessage = err;
          } else if (err.errors && Array.isArray(err.errors) && err.errors.length > 0) {
            errorMessage = err.errors[0];
          } else if (err.message) {
            errorMessage = err.message;
          }
        } else if (error?.message) {
          errorMessage = error.message;
        }

        this.toastr.error(errorMessage);   
        observer.error(new HttpErrorResponse(error));
        this.loader.hide(); 
      }
    });
  });
}

  getByModel<T>(url: string, options: object): Observable<T> {
    let response = this.http.get<GeneralResponse<T>>(url, options).pipe(shareReplay(1));
    return this.wrapRequest(response);
  }

  getById<T>(url: string, options?: object): Observable<T> {
    let response = this.http.get<GeneralResponse<T>>(url, options).pipe(shareReplay(1));
    return this.wrapRequest(response);
  }

  post<T>(url: string, body: object, type?: object): Observable<T> {
    let response = this.http.post<GeneralResponse<T>>(url, body, type).pipe(shareReplay(1));
    return this.wrapRequest(response);
  }

  put<T>(url: string, body: object): Observable<T> {
    let response = this.http.put<GeneralResponse<T>>(url, body).pipe(shareReplay(1));
    return this.wrapRequest(response);
  }

  deleteByModel<T>(url: string, options: object): Observable<T> {
    let response = this.http.delete<GeneralResponse<T>>(url, options).pipe(shareReplay(1));
    return this.wrapRequest(response);
  }
}
