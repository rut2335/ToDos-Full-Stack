export interface LoginResponse {
  success: boolean;
  message: string;
  userName: string;
  email: string;
  token: string;
}