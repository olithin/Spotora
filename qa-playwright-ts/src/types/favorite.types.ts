export interface CreateFavoriteRequest {
  placeId: string;
}

export interface FavoriteDto {
  id: string;
  placeId: string;
  placeName: string;
  citySlug: string;
  createdAt: string;
}
