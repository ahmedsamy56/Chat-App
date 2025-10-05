import { Component, inject, ViewChild } from '@angular/core';
import { CommonModule, NgIf } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { AlertModule } from 'ngx-bootstrap/alert';
import { ButtonsModule } from 'ngx-bootstrap/buttons';
import { Router } from '@angular/router';
import { RegisterRequest } from '../../models/RegisterRequest';
import { AccountService } from '../../services/account-service';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-register',
  imports: [CommonModule, FormsModule, AlertModule, ButtonsModule],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {
  private accountService = inject(AccountService);
  private router = inject(Router);

  selectedFile: File | null = null;
  imagePreview: string | null = null;
  showPassword = false;
  isLoading = false;
  errorMessage = '';
  successMessage = '';
  private destroy$ = new Subject<void>();
  @ViewChild('registerForm') registerForm!: NgForm;



  registerData = {
    fullName: '',
    email: '',
    phoneNumber: '',
    password: '',
    confirmPassword: '',
    agreeTerms: false,
    profileImageFile: undefined as File | undefined,
  };




  get passwordMismatch(): boolean {
    return (
      this.registerData.password !== this.registerData.confirmPassword &&
      this.registerData.confirmPassword.length > 0
    );
  }

  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      const file = input.files[0];

      if (file.size > 5 * 1024 * 1024) {
        this.errorMessage = 'File size must be less than 5MB';
        return;
      }

      if (!file.type.startsWith('image/')) {
        this.errorMessage = 'Please select a valid image file';
        return;
      }

      this.selectedFile = file;
      this.registerData.profileImageFile = file;

      // Create preview
      const reader = new FileReader();
      reader.onload = (e) => {
        this.imagePreview = e.target?.result as string;
      };
      reader.readAsDataURL(file);

      this.errorMessage = ''; 
    }
  }

  removeImage() {
    this.selectedFile = null;
    this.registerData.profileImageFile = undefined;
    this.imagePreview = null;

    const fileInput = document.getElementById(
      'profileImage'
    ) as HTMLInputElement;
    if (fileInput) {
      fileInput.value = '';
    }
  }

  async onRegister() {
    if (this.passwordMismatch) {
      this.errorMessage = 'Passwords do not match';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.accountService
      .register(this.registerData)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response) => {
          if (response?.succeeded) {
            this.successMessage = response.message || 'Account created!';
            this.resetForm();
          }
        },
        error: (err) => {
          this.errorMessage =
            err.error?.Message || err.error?.message || 'Something went wrong.';
          this.isLoading = false;
        },
        complete: () => {
          this.isLoading = false;
        },
      });
  }

  private resetForm() {
    this.registerForm.resetForm({
      fullName: '',
      email: '',
      phoneNumber: '',
      password: '',
      confirmPassword: '',
      agreeTerms: false,
    });

    this.registerData.profileImageFile = undefined;
    this.removeImage();
  }

  switchToLogin(event: Event) {
    event.preventDefault();
    this.router.navigate(['/login']);
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
