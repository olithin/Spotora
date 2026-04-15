export interface ApiResponse<T> {
  success: boolean;
  data: T;
  message: string | null;
}

export interface ApiErrorResponse {
  success: boolean;
  message: string;
  errors: string[] | null;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  hasMore: boolean;
}

export interface AuthResponse {
  token: string;
  email: string;
  role: string;
}

export interface CityDto {
  id: string;
  name: string;
  slug: string;
  country: string;
  description: string | null;
}

export interface PlaceDto {
  id: string;
  name: string;
  slug: string;
  description: string | null;
  address: string | null;
  citySlug: string;
  averageRating: number | null;
  reviewCount: number;
  priceLevel: string | null;
  categories: string[];
  isVerified: boolean;
}

export interface StayDto {
  id: string;
  placeId: string;
  placeName: string;
  placeAddress: string | null;
  citySlug: string;
  stayType: string;
  averageRating: number | null;
  reviewCount: number;
}

export interface LocalProductDto {
  id: string;
  name: string;
  description: string | null;
  price: number;
  productCategory: string;
  sellerType: string;
  citySlug: string;
}

export interface FavoriteDto {
  id: string;
  placeId: string;
  placeName: string;
  createdAt: string;
}

export interface ReviewDto {
  id: string;
  placeId: string;
  rating: number;
  comment: string | null;
  createdAt: string;
}
