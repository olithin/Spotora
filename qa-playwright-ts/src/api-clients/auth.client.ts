import { API } from '../constants/endpoints.js';
import type { LoginRequest, RegisterRequest } from '../types/requests.js';
import { BaseApiClient } from './base.client.js';

export class AuthApiClient extends BaseApiClient {
  async login(credentials: LoginRequest) {
    return this.post(API.AUTH.LOGIN, credentials);
  }

  async register(credentials: RegisterRequest) {
    return this.post(API.AUTH.REGISTER, credentials);
  }
}
