export interface CreateReviewRequest {
  placeId: string;
  rating: number;
  comment: string | null;
}

export interface ReviewDto {
  id: string;
  placeId: string;
  userEmail: string;
  rating: number;
  comment: string | null;
  createdAt: string;
}
