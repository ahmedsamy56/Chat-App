import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AlertModule } from 'ngx-bootstrap/alert';
import { ButtonsModule } from 'ngx-bootstrap/buttons';
import { Router } from '@angular/router';
import { LoginRequest } from '../../models/LoginRequest';
import { AuthService } from '../../services/auth-service';

@Component({
  selector: 'app-login',
  imports: [CommonModule, FormsModule, AlertModule, ButtonsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  loginData = {
    email: '',
    password: '',
    rememberMe: false,
  };

  showPassword = false;
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  constructor(private authService: AuthService, private router: Router) {}

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }

  async onLogin() {
    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    const loginRequest: LoginRequest = {
      email: this.loginData.email,
      password: this.loginData.password,
    };

    this.authService.login(loginRequest).subscribe({
      next: (response) => {
        if (response?.succeeded && response.statusCode === 200) {
          this.authService.processLoginSuccess(response.data);
          this.successMessage = 'Login successful! Redirecting...';
          this.router.navigate(['/chat']);
        } else {
          this.errorMessage =
            response?.message || 'Login failed. Please try again.';
          this.isLoading = false;
        }
      },
      error: (err) => {
        if (err.error?.Message || err.error?.message) {
          this.errorMessage = err.error.Message || err.error.message;
        } else if (err.status === 401) {
          this.errorMessage =
            'Invalid email or password. Please check your credentials.';
        } else {
          this.errorMessage =
            'An error occurred during login. Please try again.';
        }
        this.isLoading = false;
      },
      complete: () => {
        this.isLoading = false;
      },
    });
  }

  switchToRegister(event: Event) {
    event.preventDefault();
    this.router.navigate(['/register']);
  }
}
