import type { APIRequestContext, APIResponse } from '@playwright/test';
import { ApiPaths } from '../constants/apiPaths';

export interface PlacesQuery {
  citySlug?: string;
  categorySlug?: string;
  isFeatured?: boolean;
  search?: string;
  page?: number;
  pageSize?: number;
}

export class PlacesApiClient {
  constructor(private readonly request: APIRequestContext) {}

  getAll(query: PlacesQuery = {}): Promise<APIResponse> {
    return this.request.get(ApiPaths.places, { params: query as Record<string, string | number | boolean> });
  }

  getById(id: string): Promise<APIResponse> {
    return this.request.get(ApiPaths.placeById(id));
  }
}
