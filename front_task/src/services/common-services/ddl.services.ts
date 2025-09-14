import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Constants } from '../../Constants';

export interface DDLDto {
  id: number;
  name: string;
}

@Injectable({
  providedIn: 'root'
})
export class DdlService {
  constructor(private http: HttpClient) {}

  getDDL(key: string,id?:number): Observable<DDLDto[]> {
    if(id){

      return this.http.get<DDLDto[]>(`${Constants.DDL_API_URL}?key=${key}&id=${id}`);
    }else{
      return this.http.get<DDLDto[]>(`${Constants.DDL_API_URL}?key=${key}`);

    }
  }
}
 