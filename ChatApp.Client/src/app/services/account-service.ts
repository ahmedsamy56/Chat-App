import { Injectable } from '@angular/core';
import { ApiResponse } from '../models/ApiResponse';
import { RegisterRequest } from '../models/RegisterRequest';
import { Observable } from 'rxjs';
import { HttpClient, HttpParams } from '@angular/common/http';
import { UserInfo } from '../models/UserInfo';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class AccountService {
  private apiUrl = `${environment.apiUrl}/AppUser`;
  constructor(private http: HttpClient) {}

  register(registerData: RegisterRequest): Observable<ApiResponse> {
    const formData = new FormData();

    formData.append('FullName', registerData.fullName);
    formData.append('Email', registerData.email);
    formData.append('PhoneNumber', registerData.phoneNumber);
    formData.append('Password', registerData.password);
    formData.append('ConfirmPassword', registerData.confirmPassword);

    if (registerData.profileImageFile) {
      formData.append('ProfileImageFile', registerData.profileImageFile);
    }

    return this.http.post<ApiResponse>(`${this.apiUrl}/register`, formData);
  }

  getChatUsers(): Observable<ApiResponse<UserInfo[]>> {
    return this.http.get<ApiResponse<UserInfo[]>>(`${this.apiUrl}/chat-users`);
  }

  searchUsers(term: string): Observable<ApiResponse<UserInfo[]>> {
    const params = new HttpParams().set('term', term);
    return this.http.get<ApiResponse<UserInfo[]>>(`${this.apiUrl}/search`, { params });
  }

  searchNewUsers(term: string): Observable<ApiResponse<UserInfo[]>> {
    const params = new HttpParams().set('term', term);
    return this.http.get<ApiResponse<UserInfo[]>>(`${this.apiUrl}/search-new`, { params });
  }

  updateProfile(fullName: string, phoneNumber: string): Observable<ApiResponse<string>> {
    return this.http.put<ApiResponse<string>>(`${this.apiUrl}/profile`, {
      fullName,
      phoneNumber
    });
  }

  updateProfileImage(imageFile: File): Observable<ApiResponse<string>> {
    const formData = new FormData();
    formData.append('imageFile', imageFile);
    return this.http.put<ApiResponse<string>>(`${this.apiUrl}/profile-image`, formData);
  }

  changePassword(currentPassword: string, newPassword: string, confirmPassword: string): Observable<ApiResponse<string>> {
    return this.http.put<ApiResponse<string>>(`${this.apiUrl}/change-password`, {
      currentPassword,
      newPassword,
      confirmPassword
    });
  }
}
