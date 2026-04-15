export interface StayDto {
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
