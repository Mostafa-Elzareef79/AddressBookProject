export interface loginModel{
    email: string;
    password: string;
}
export interface loginResponse {
  accessToken: string;
  refreshToken: string;
  expireDate: string;
  userId: string;
  email: string;
  fullName: string; 
}
export interface registerModel{

  username: string,
  phoneNumber: string,
  email: string,
  password: string

}
export interface checkLoginResponse{
  loggedIn:boolean
}
export interface AccessTokenResponse {
  accessToken: string;
  refreshToken: string;
  ExpireDate: Date;
}