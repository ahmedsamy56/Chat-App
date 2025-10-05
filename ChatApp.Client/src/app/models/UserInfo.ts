export interface UserInfo {
  id: string;
  fullName: string;
  email: string;
  phoneNumber: string;
  profileImage: string;
  unreadMessagesCount?: number;
}