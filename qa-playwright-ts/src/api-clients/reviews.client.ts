import { API } from '../constants/endpoints.js';
import type { CreateReviewRequest } from '../types/requests.js';
import { BaseApiClient } from './base.client.js';

export class ReviewsApiClient extends BaseApiClient {
  async create(data: CreateReviewRequest) {
    return this.post(API.REVIEWS.CREATE, data);
  }
}
