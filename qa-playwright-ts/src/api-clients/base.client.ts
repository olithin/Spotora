import type { APIRequestContext, APIResponse } from '@playwright/test';

export class BaseApiClient {
  constructor(protected readonly context: APIRequestContext) {}

  protected async get(url: string, params?: Record<string, string>): Promise<APIResponse> {
    return this.context.get(url, { params });
  }

  protected async post(url: string, data?: unknown): Promise<APIResponse> {
    return this.context.post(url, { data });
  }
}
