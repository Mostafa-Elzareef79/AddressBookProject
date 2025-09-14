// department.service.ts
import { Injectable, Injector } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { BaseAPIService, GeneralResponse } from '../../shared/BaseAPIService';
import { Constants } from '../../Constants';
import { DepartmentModel, IdDepartmentModel, DepartmentResponse } from '../../interfaces/department';

@Injectable({
  providedIn: 'root'
})
export class DepartmentService extends BaseAPIService {
 constructor(injector: Injector) { 
    super( injector);
  }

  addDepartment(body: DepartmentModel) {
    return this.post<GeneralResponse<number>>(`${Constants.ADD_DEPARTMENT_API_URL}`, body);
  }

  editDepartment(body: DepartmentModel) {
    return this.put<GeneralResponse<number>>(`${Constants.EDIT_DEPARTMENT_API_URL}`, body);
  }

  deleteDepartment(body: IdDepartmentModel) {
    return this.deleteByModel<GeneralResponse<number>>(`${Constants.Delete_DEPARTMENT_API_URL}`, { body });
  }

  getAllDepartments(): Observable<GeneralResponse<DepartmentResponse[]>> {
    return this.getByModel<GeneralResponse<DepartmentResponse[]>>(`${Constants.GET_ALL_DEPARTMENT_API_URL}`,{});
  }

getDepartmentById(data: IdDepartmentModel) {
    return this.getById<GeneralResponse<DepartmentResponse>>(
      `${Constants.GET_BY_ID_DEPARTMENT_API_URL}?Id=${data.Id}`,
    );
}
}
