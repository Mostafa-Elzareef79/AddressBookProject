export interface AddressBookModel {
  Id: number;
  FullName: string;
  JobId: number;
  DepartmentId: number;
  MobileNumber: string;
  DateOfBirth: Date;
  Address: string;
  Email: string;
  Password: string;
  PhotoUrl?: string;
  UserId: number;
}


export interface SearchAddressBookQuery {
  FullName?: string;
  JobId?: number;
  DepartmentId?: number;
  MobileNumber?: string;
  Email?: string;
  Address?: string;
  DateOfBirthFrom?: Date;
  DateOfBirthTo?: Date;
  UserId?: number;
  Page?: number;
  PageSize?: number;
}


export interface SearchAddressBookResponse {
  Id: number;
  FullName: string;
  JobId: number;
  JobTitle?: string;
  DepartmentId: number;
  DepartmentName?: string;
  MobileNumber: string;
  DateOfBirth: string;
  Address: string;
  Email: string;
  PhotoUrl?: string;
  PhotoName?: string;
  Age: number;
}


