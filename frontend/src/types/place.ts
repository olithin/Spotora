export interface PlaceDto {
  id: string;
  name: string;
  description: string | null;
  address: string | null;
  latitude: number | null;
  longitude: number | null;
  priceLevel: string | null;
  averageRating: number | null;
  isFeatured: boolean;
  monetizationType: string;
  categories: string[];
}

export interface PlaceDetailDto {
  id: string;
  citySlug: string;
  name: string;
  description: string | null;
  address: string | null;
  latitude: number | null;
  longitude: number | null;
  priceLevel: string | null;
  averageRating: number | null;
  isFeatured: boolean;
  monetizationType: string;
  categories: string[];
  stayInfo: StayInfoDto | null;
  reviews: ReviewDto[];
  activePromotions: PromotionDto[];
  openingHours: OpeningHourDto[];
}

export interface StayInfoDto {
  id: string;
  placeId: string;
  placeName: string;
  placeAddress: string | null;
  stayType: string;
  priceFrom: number | null;
  priceTo: number | null;
  bookingUrl: string | null;
  directPhone: string | null;
  hasAvailabilityInfo: boolean;
  averageRating: number | null;
}

export interface ReviewDto {
  id: string;
  placeId: string;
  userId: string;
  rating: number;
  comment: string;
  createdAt: string;
}

export interface PromotionDto {
  id: string;
  title: string;
  description: string | null;
  startDate: string;
  endDate: string;
  isSponsored: boolean;
}

export interface OpeningHourDto {
  dayOfWeek: string;
  openTime: string | null;
  closeTime: string | null;
  isClosed: boolean;
}
