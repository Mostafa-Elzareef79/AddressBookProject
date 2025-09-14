import { Component } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { NavbarComponent } from '../core/feature-module/Shared-comonent/navbar/navbar.component';
import { CommonModule } from '@angular/common';
import { LoaderService } from '../services/common-services/loader.services';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet,NavbarComponent,CommonModule, MatProgressSpinnerModule ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  loadingAuth = true;
  title = '3Pillars_task';
  loading$ :any
  constructor(private router: Router,private loader: LoaderService) {
    this.loading$ = this.loader.loading$;
      this.loader.loading$.subscribe(state => {
    this.loadingAuth = state;
  });
  }

isAuthPage(): boolean {
  const authPage = this.router.url.includes('/login') || this.router.url.includes('/register');
  return authPage || this.loadingAuth;
}
}
