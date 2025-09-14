// job.service.ts
import { Injectable, Injector } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { BaseAPIService, GeneralResponse } from '../../shared/BaseAPIService';
import { Constants } from '../../Constants';
import { IdJobModel, JobModel, JobResponse } from '../../interfaces/jobs';

@Injectable({
  providedIn: 'root'
})
export class JobService extends BaseAPIService {
 constructor(injector: Injector) { 
    super( injector);
  }

  addJob(body: JobModel) {
    return this.post<GeneralResponse<number>>(`${Constants.ADD_JOBS_API_URL}`, body);
  }

  editJob(body: JobModel) {
    return this.put<GeneralResponse<number>>(`${Constants.EDIT_JOBS_API_URL}`, body);
  }

  deleteJob(body: IdJobModel) {
    return this.deleteByModel<GeneralResponse<number>>(`${Constants.Delete_JOBS_API_URL}`, { body });
  }

  getAllJobs(): Observable<GeneralResponse<JobResponse[]>> {
    return this.getByModel<GeneralResponse<JobResponse[]>>(`${Constants.GET_ALL_JOBS_API_URL}`, {});
  }

  getJobById(data: IdJobModel) {
    return this.getById<GeneralResponse<JobResponse>>(
      `${Constants.GET_BY_ID_JOBS_API_URL}?Id=${data.Id}`
    );
  }
}
