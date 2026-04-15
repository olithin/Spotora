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
