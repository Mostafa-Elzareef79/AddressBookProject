import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { FormGroup, FormControl, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { EncryptionUtil } from '../../shared/encryption-util';
import { loginModel } from '../../interfaces/auth';
import { ToastrService } from 'ngx-toastr';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { AuthService } from '../../services/login/auth.service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-login-user',
  standalone: true,
  imports: [ReactiveFormsModule,   CommonModule, FormsModule,HttpClientModule,MatIconModule],
  templateUrl: './login-user.component.html',
  styleUrl: './login-user.component.css'
})
export class LoginUserComponent {
  model: any = {};
  isSubmitted = false;
  signInForm: FormGroup = new FormGroup({});
  formError: boolean = false;
  fillForm: boolean = false;
  constructor(private accountService: AuthService, private router: Router, private encryptionUtil: EncryptionUtil,private toaster: ToastrService) {



   }

  ngOnInit(): void {
    this.initializeForm();
  }

  initializeForm(): void {
    this.signInForm = new FormGroup({
      email: new FormControl('', [Validators.required, Validators.email]),
      password: new FormControl('', [
        Validators.required,
      ]), 
    });

  }
navigate(){
  this.router.navigate(['/register']);
}
  login() {
    debugger
    this.isSubmitted = true;
    let email = this.signInForm.value['email'];
    let password = this.signInForm.value['password'];
    if (!this.email?.valid || !this.password?.valid) {
      return;
    }
    let loginModel:loginModel=
    {
      email:email,
      password:this.encryptionUtil.encryptWithPublicKey(password)
    }
    this.accountService.login(loginModel).subscribe({
      next: (response) => {
        debugger
    localStorage.setItem("access_token", response.data.accessToken);
    localStorage.setItem("refresh_token", response.data.refreshToken);
    localStorage.setItem("expire_date", response.data.expireDate);
    localStorage.setItem("user_info", JSON.stringify({
      userId: response.data.userId,
      email: response.data.email,
      fullName: response.data.fullName
    }));
        // this.toaster.success("logged in successfully");
        this.router.navigate(['/home']);
      },
      error: () => {
        this.formError = true;
      },
    });
  }

  get email() {
    return this.signInForm.get("email")
  }

  get password() {
    return this.signInForm.get("password")
  }

}
