import type { APIRequestContext, APIResponse } from '@playwright/test';
import { ApiPaths } from '../constants/apiPaths';

export interface StaysQuery {
  citySlug?: string;
  stayType?: string;
  page?: number;
  pageSize?: number;
}

export class StaysApiClient {
  constructor(private readonly request: APIRequestContext) {}

  getAll(query: StaysQuery = {}): Promise<APIResponse> {
    return this.request.get(ApiPaths.stays, { params: query as Record<string, string | number> });
  }
}
