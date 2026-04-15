import type { APIRequestContext, APIResponse } from '@playwright/test';
import { ApiPaths } from '../constants/apiPaths';

export interface LocalProductsQuery {
  citySlug?: string;
  productCategorySlug?: string;
  isVerified?: boolean;
  sellerType?: string;
  page?: number;
  pageSize?: number;
}

export class LocalProductsApiClient {
  constructor(private readonly request: APIRequestContext) {}

  getAll(query: LocalProductsQuery = {}): Promise<APIResponse> {
    return this.request.get(ApiPaths.localProducts, {
      params: query as Record<string, string | number | boolean>,
    });
  }

  getById(id: string): Promise<APIResponse> {
    return this.request.get(ApiPaths.localProductById(id));
  }
}
