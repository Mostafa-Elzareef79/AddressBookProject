import { Injectable, Injector } from '@angular/core';
import { BaseAPIService, GeneralResponse } from '../../shared/BaseAPIService';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Constants } from '../../Constants';
import { catchError } from 'rxjs/internal/operators/catchError';
import { Observable, of } from 'rxjs';
import { AddressBookModel, SearchAddressBookQuery, SearchAddressBookResponse } from '../../interfaces/address-book';
import { deleteModel } from './../../interfaces/common';

@Injectable({
  providedIn: 'root'
})
export class AddressBookService extends BaseAPIService{
    constructor(injector: Injector) { 
       super( injector);
     }
  addAddressBook(body: AddressBookModel) {
    return this.post<GeneralResponse<number>>(`${Constants.ADD_ADDRESS_BOOK_API_URL}`, body);
  }

  editAddressBook(body: AddressBookModel) {
    return this.put<GeneralResponse<number>>(`${Constants.EDIT_ADDRESS_BOOK_API_URL}`, body);
  }

  deleteAddressBook(deleteModel:deleteModel) {
       return this.deleteByModel<GeneralResponse<number>>(
        `${Constants.DELETE_ADDRESS_BOOK_API_URL}`,{ body: deleteModel });
  }

  searchAddressBooks(query: SearchAddressBookQuery) {

    return this.getByModel<GeneralResponse<SearchAddressBookResponse[]>>(`${Constants.SEARCH_ADDRESS_BOOK_API_URL}`, query)
  }

  getAddressBookById(id: number) {
    return this.getById<GeneralResponse<any>>(
      `${Constants.GET_BYID_ADDRESS_BOOK_API_URL}?Id=${id}`,
    );
  }

    uploadFile(file: File): Observable<any> {
  const formData = new FormData();
  formData.append('file', file);

  return this.http.post<any>(`${Constants.UPLOADS_API_URL}`, formData);
}
    

exportExel() {
  return this.getById<GeneralResponse<any>>(
    `${Constants.Excel_API_URL}`,
  );
}
  

}
