import type { APIRequestContext, APIResponse } from '@playwright/test';
import { ApiPaths } from '../constants/apiPaths';

export class CitiesApiClient {
  constructor(private readonly request: APIRequestContext) {}

  getAll(): Promise<APIResponse> {
    return this.request.get(ApiPaths.cities);
  }

  getBySlug(slug: string): Promise<APIResponse> {
    return this.request.get(ApiPaths.cityBySlug(slug));
  }
}
