import type { LoginRequest } from '../types';

export function buildLoginRequest(email: string, password: string): LoginRequest {
  return { email, password };
}
