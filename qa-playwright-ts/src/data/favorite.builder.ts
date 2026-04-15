import type { CreateFavoriteRequest } from '../types/requests.js';

export function buildFavorite(placeId: string): CreateFavoriteRequest {
  return { placeId };
}
