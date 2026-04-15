export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
}

export interface CreateFavoriteRequest {
  placeId: string;
}

export interface CreateReviewRequest {
  placeId: string;
  rating: number;
  comment?: string;
}
