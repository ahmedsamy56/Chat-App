export interface LoginRequest {
  email: string;
  password: string;
}

export interface RefreshTokenRequest {
  accessToken: string;
  refreshToken: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiration: string;
  refreshTokenExpiration: string;
  userInfo: UserInfo;
}

export interface UserInfo {
  id: string;
  fullName: string;
  email: string;
  phoneNumber: string;
  profileImage?: string;
  roles: string[];
}

export interface ApiResponse<T> {
  statusCode: number;
  succeeded: boolean;
  message: string;
  data: T;
  meta?: any;
  errors?: string[];
}
