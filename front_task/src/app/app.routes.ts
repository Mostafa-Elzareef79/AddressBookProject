import { Routes } from '@angular/router';
import { authGuard } from '../guards/auth.guard';
import { loginGuard } from '../guards/login.guard';
       // عدله حسب مكان الفايل

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },
  {
    path: 'login',
 loadComponent: () =>
  import('../auth/login-user/login-user.component').then((m) => m.LoginUserComponent), canActivate: [loginGuard]  
  },
    {
    path: 'register',
 loadComponent: () =>
  import('../auth/register/register.component').then((m) => m.RegisterComponent)
  },
  {
    path: 'home',
    loadComponent: () =>
      import('../core/feature-module/home/mange-address-books/home.component').then((m) => m.HomeComponent),
    canActivate: [authGuard]  
  },
    {
    path: 'jobs',
    loadComponent: () =>
      import('../core/feature-module/jobs/manage-jobs/manage-jobs.component').then((m) => m.ManageJobsComponent),
    canActivate: [authGuard]  
  },
    {
    path: 'department',
    loadComponent: () =>
      import('../core/feature-module/department/manage-department/manage-department.component').then((m) => m.ManageDepartmentComponent),
    canActivate: [authGuard]  
  },
];
