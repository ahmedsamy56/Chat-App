import { UserInfo } from "./UserInfo";

export interface LoginData {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiration: string;
  refreshTokenExpiration: string;
  userInfo: UserInfo;
}