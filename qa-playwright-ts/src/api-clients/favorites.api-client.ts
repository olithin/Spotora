import type { APIRequestContext, APIResponse } from '@playwright/test';
import { ApiPaths } from '../constants/apiPaths';
import type { CreateFavoriteRequest } from '../types';

export class FavoritesApiClient {
  constructor(private readonly request: APIRequestContext) {}

  getMine(): Promise<APIResponse> {
    return this.request.get(ApiPaths.myFavorites);
  }

  create(body: CreateFavoriteRequest): Promise<APIResponse> {
    return this.request.post(ApiPaths.favorites, { data: body });
  }
}
