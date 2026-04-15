import client from './client';
import type { ApiResponse, LoginRequest, RegisterRequest, AuthResponse } from '../types';

export const authService = {
  login: (data: LoginRequest) =>
    client.post<ApiResponse<AuthResponse>>('/auth/login', data).then((r) => r.data),

  register: (data: RegisterRequest) =>
    client.post<ApiResponse<AuthResponse>>('/auth/register', data).then((r) => r.data),
};
