import { Component, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth-service';
import { AccountService } from '../../services/account-service';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './profile.html',
  styleUrl: './profile.css',
})
export class Profile {
  private authService = inject(AuthService);
  private accountService = inject(AccountService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  fullName: string = '';
  email: string = '';
  phoneNumber: string = '';
  profileImage?: string;
  originalProfileImage?: string;
  selectedFile?: File;
  isLoading: boolean = false;
  
  // Password change fields
  currentPassword: string = '';
  newPassword: string = '';
  confirmPassword: string = '';
  passwordErrors: string[] = [];

  ngOnInit(): void {
    const user = this.authService.getCurrentUser();
    if (user) {
      this.fullName = user.fullName ?? '';
      this.email = user.email ?? '';
      this.phoneNumber = user.phoneNumber ?? '';
      this.profileImage = user.profileImage;
      this.originalProfileImage = user.profileImage;
    }
  }

  getUserImage(imgName: string | undefined): string {
    if (imgName == undefined) return `${environment.baseUrl}/Users/DefaultProfile.jpeg`;
    return `${environment.baseUrl}${imgName}`;
  }

  getDisplayImage(): string {
    if (this.selectedFile && this.profileImage && this.profileImage.startsWith('data:')) {
      return this.profileImage;
    }
    return this.getUserImage(this.originalProfileImage);
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile = file;
      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.profileImage = e.target.result;
        this.cdr.detectChanges(); 
      };
      reader.readAsDataURL(file);
    }
  }

  save(): void {
    if (this.isLoading) return;
    
    this.isLoading = true;
    
    this.accountService.updateProfile(this.fullName, this.phoneNumber).subscribe({
      next: (response) => {
        if (response.succeeded) {
          if (this.selectedFile) {
            this.accountService.updateProfileImage(this.selectedFile).subscribe({
              next: (imageResponse) => {
                this.isLoading = false;
                if (imageResponse.succeeded) {
                  console.log(imageResponse.data)

                  // Update local user data
                  const user = this.authService.getCurrentUser();
                  if (user) {
                    user.fullName = this.fullName;
                    user.phoneNumber = this.phoneNumber;
                    user.profileImage = imageResponse.data;

                    this.authService.updateCurrentUser(user);
                  }
                  this.router.navigate(['/chat']);
                } 
              },
              error: (error) => {
                this.isLoading = false;
                alert('Error updating profile image: ' + error.error.message);
              }
            });
          } else {
            const user = this.authService.getCurrentUser();
            if (user) {
              user.fullName = this.fullName;
              user.phoneNumber = this.phoneNumber;
              this.authService.updateCurrentUser(user);
            }
            this.isLoading = false;
            this.router.navigate(['/chat']);
          }
        }
      },
      error: (error) => {
        this.isLoading = false;
        if (error.error?.Message || error.error?.message) {
         this.passwordErrors = ['Error changing password: ' + error.error.Message || error.error.message];
        }
        
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/chat']);
  }

  isPasswordFormValid(): boolean {
    return this.currentPassword.trim() !== '' && 
           this.newPassword.trim() !== '' && 
           this.confirmPassword.trim() !== '' &&
           this.newPassword === this.confirmPassword;
  }

  changePassword(): void {
    if (!this.isPasswordFormValid() || this.isLoading) return;

    this.isLoading = true;
    this.passwordErrors = [];
    
    this.accountService.changePassword(this.currentPassword, this.newPassword, this.confirmPassword).subscribe({
      next: (response) => {
        this.isLoading = false;
        if (response.succeeded) {
          this.passwordErrors = ['Password changed successfully!'];
        } 
      },
      error: (error) => {
        this.isLoading = false;
        if (error.error?.Message || error.error?.message) {
         this.passwordErrors = ['Error changing password: ' + error.error.Message || error.error.message];
        }
        
      }
    });
  }

  clearPasswordFields(): void {
    this.currentPassword = '';
    this.newPassword = '';
    this.confirmPassword = '';
    this.passwordErrors = [];
  }
}


