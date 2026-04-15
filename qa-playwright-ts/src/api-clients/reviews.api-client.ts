import type { APIRequestContext, APIResponse } from '@playwright/test';
import { ApiPaths } from '../constants/apiPaths';
import type { CreateReviewRequest } from '../types';

export class ReviewsApiClient {
  constructor(private readonly request: APIRequestContext) {}

  create(body: CreateReviewRequest): Promise<APIResponse> {
    return this.request.post(ApiPaths.reviews, { data: body });
  }
}
