import { Injectable } from '@angular/core';
import { UserInfo } from '../models/UserInfo';
import {BehaviorSubject,catchError,EMPTY,Observable,of,switchMap} from 'rxjs';
import { LoginData } from '../models/LoginData';
import { ApiResponse } from '../models/ApiResponse';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { LoginRequest } from '../models/LoginRequest';
import { RefreshTokenRequest } from '../models/RefreshTokenRequest';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private authApiUrl = `${environment.apiUrl}/Auth`;

  
  private currentUserSubject = new BehaviorSubject<UserInfo | null>(null);
  private isAuthenticatedSubject = new BehaviorSubject<boolean>(false);
  private accessTokenSubject = new BehaviorSubject<string | null>(null);

  public currentUser$ = this.currentUserSubject.asObservable();
  public isAuthenticated$ = this.isAuthenticatedSubject.asObservable();
  public accessToken$ = this.accessTokenSubject.asObservable();

  private refreshTokenTimer: any;

  constructor(private http: HttpClient, private router: Router) {
    this.initializeFromStorage();
  }

  private initializeFromStorage() {
    const accessToken = localStorage.getItem('accessToken');
    const refreshToken = localStorage.getItem('refreshToken');
    const userInfo = localStorage.getItem('userInfo');
    const accessTokenExpiration = localStorage.getItem('accessTokenExpiration');
    const refreshTokenExpiration = localStorage.getItem(
      'refreshTokenExpiration'
    );

    if (
      accessToken &&
      refreshToken &&
      userInfo &&
      accessTokenExpiration &&
      refreshTokenExpiration
    ) {
      const user = JSON.parse(userInfo);
      const accessExp = new Date(accessTokenExpiration);
      const refreshExp = new Date(refreshTokenExpiration);
      const now = new Date();

      if (refreshExp > now) {
        this.currentUserSubject.next(user);
        this.accessTokenSubject.next(accessToken);
        this.isAuthenticatedSubject.next(true);

        if (accessExp <= now) {
          this.refreshAccessToken().subscribe();
        } else {
          this.scheduleTokenRefresh(accessExp);
        }

        this.scheduleLogout(refreshExp);
      } else {
        this.logout();
      }
    }
  }

  login(loginData: LoginRequest): Observable<ApiResponse<LoginData>> {
    return this.http.post<ApiResponse<LoginData>>(
      `${this.authApiUrl}/login`,
      loginData
    );
  }

  processLoginSuccess(loginResponse: LoginData) {
    localStorage.setItem('accessToken', loginResponse.accessToken);
    localStorage.setItem('refreshToken', loginResponse.refreshToken);
    localStorage.setItem(
      'accessTokenExpiration',
      loginResponse.accessTokenExpiration
    );
    localStorage.setItem(
      'refreshTokenExpiration',
      loginResponse.refreshTokenExpiration
    );
    localStorage.setItem('userInfo', JSON.stringify(loginResponse.userInfo));

    this.currentUserSubject.next(loginResponse.userInfo);
    this.accessTokenSubject.next(loginResponse.accessToken);
    this.isAuthenticatedSubject.next(true);

    const accessTokenExpiration = new Date(loginResponse.accessTokenExpiration);
    const refreshTokenExpiration = new Date(
      loginResponse.refreshTokenExpiration
    );

    this.scheduleTokenRefresh(accessTokenExpiration);
    this.scheduleLogout(refreshTokenExpiration);
  }

  refreshAccessToken(): Observable<ApiResponse<LoginData>> {
    const accessToken = localStorage.getItem('accessToken');
    const refreshToken = localStorage.getItem('refreshToken');

    if (!accessToken || !refreshToken) {
      this.logout();
      return EMPTY;
    }

    const refreshRequest: RefreshTokenRequest = {
      accessToken: accessToken,
      refreshToken: refreshToken,
    };

    return this.http
      .post<ApiResponse<LoginData>>(
        `${this.authApiUrl}/refresh-token`,
        refreshRequest
      )
      .pipe(
        switchMap((response) => {
          if (response.succeeded) {
            this.processLoginSuccess(response.data);
          } else {
            this.logout();
          }
          return of(response);
        }),
        catchError((error) => {
          this.logout();
          return of(null as any);
        })
      );
  }

  private scheduleTokenRefresh(expirationDate: Date) {
    if (this.refreshTokenTimer) {
      clearTimeout(this.refreshTokenTimer);
    }

    const now = new Date().getTime();
    const expiration = expirationDate.getTime();
    const refreshTime = expiration - now;

    if (refreshTime > 0) {
      this.refreshTokenTimer = setTimeout(() => {
        this.refreshAccessToken().subscribe();
      }, refreshTime);
    } else {
      this.refreshAccessToken().subscribe();
    }
  }

  private scheduleLogout(refreshTokenExpiration: Date) {
    const now = new Date().getTime();
    const expiration = refreshTokenExpiration.getTime();
    const timeUntilLogout = expiration - now;

    if (timeUntilLogout > 0) {
      setTimeout(() => {
        this.logout();
      }, timeUntilLogout);
    }
  }

  logout() {
    if (this.refreshTokenTimer) {
      clearTimeout(this.refreshTokenTimer);
    }

    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('accessTokenExpiration');
    localStorage.removeItem('refreshTokenExpiration');
    localStorage.removeItem('userInfo');

    this.currentUserSubject.next(null);
    this.accessTokenSubject.next(null);
    this.isAuthenticatedSubject.next(false);

    this.router.navigate(['/login']);
  }

  getCurrentUser(): UserInfo | null {
    return this.currentUserSubject.value;
  }

  updateCurrentUser(user: UserInfo): void {
    this.currentUserSubject.next(user);
    localStorage.setItem('userInfo', JSON.stringify(user));
  }

  getAccessToken(): string | null {
    return this.accessTokenSubject.value;
  }

  isAuthenticated(): boolean {
    return this.isAuthenticatedSubject.value;
  }
}
