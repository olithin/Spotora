import type { CreateReviewRequest } from '../types/requests.js';
import { randomInt } from '../utils/random.js';

export function buildReview(placeId: string, overrides?: Partial<CreateReviewRequest>): CreateReviewRequest {
  return {
    placeId,
    rating: randomInt(3, 5),
    comment: 'Great place, would recommend!',
    ...overrides,
  };
}
