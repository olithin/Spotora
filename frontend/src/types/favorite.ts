import type { PlaceDto } from './place';

export interface FavoriteDto {
  id: string;
  placeId: string;
  place: PlaceDto;
  createdAt: string;
}

export interface CreateFavoriteRequest {
  placeId: string;
}
