import type { APIRequestContext, APIResponse } from '@playwright/test';
import { ApiPaths } from '../constants/apiPaths';
import type { LoginRequest } from '../types';

export class AuthApiClient {
  constructor(private readonly request: APIRequestContext) {}

  login(body: LoginRequest): Promise<APIResponse> {
    return this.request.post(ApiPaths.authLogin, { data: body });
  }
}
