import { apiClient } from './client';
import type {
  ApiResponse,
  AuthUser,
  ForgotPasswordRequest,
  LoginRequest,
  LoginResponse,
  ResetPasswordRequest,
} from '../types';

export const authApi = {
  async login(data: LoginRequest) {
    const response = await apiClient.post<ApiResponse<LoginResponse>>('/auth/login', data);
    return response.data;
  },
  async me() {
    const response = await apiClient.get<ApiResponse<AuthUser>>('/auth/me');
    return response.data;
  },
  async changePassword(data: { currentPassword: string; newPassword: string; confirmNewPassword: string }) {
    const response = await apiClient.post<ApiResponse<null>>('/auth/change-password', data);
    return response.data;
  },
  async refresh(): Promise<LoginResponse> {
    const response = await apiClient.post<ApiResponse<LoginResponse>>('/auth/refresh', {});
    return response.data.data!;
  },
  async forgotPassword(data: ForgotPasswordRequest) {
    // Always resolves with success:true — the backend never reveals account existence.
    const response = await apiClient.post<ApiResponse<string>>('/auth/forgot-password', data);
    return response.data;
  },
  async resetPassword(data: ResetPasswordRequest) {
    const response = await apiClient.post<ApiResponse<null>>('/auth/reset-password', data);
    return response.data;
  },
};
