import client from './client';
import type { ApiResponse, CreateReviewRequest, ReviewDto } from '../types';

export const reviewService = {
  create: (data: CreateReviewRequest) =>
    client.post<ApiResponse<ReviewDto>>('/reviews', data).then((r) => r.data),
};
