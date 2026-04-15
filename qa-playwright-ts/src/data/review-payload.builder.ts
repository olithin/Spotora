import type { CreateReviewRequest } from '../types';

export function buildReviewPayload(
  placeId: string,
  rating: number,
  comment: string | null = 'Automated Spotora review',
): CreateReviewRequest {
  return { placeId, rating, comment };
}
