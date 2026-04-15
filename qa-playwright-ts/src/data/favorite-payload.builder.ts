import type { CreateFavoriteRequest } from '../types';

export function buildFavoritePayload(placeId: string): CreateFavoriteRequest {
  return { placeId };
}
