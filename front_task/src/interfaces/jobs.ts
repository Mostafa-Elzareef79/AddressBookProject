
export interface JobModel {
  Id: number;
  Title: string;
  Descreption:string
  DepartmentId:number
}

export interface IdJobModel {
  Id: number;
}

export interface JobResponse {
  id: number;
  title: string;
  descreption:string;
  departmentId:number
  departmentName:string
}
