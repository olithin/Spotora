export interface LocalProductDto {
  id: string;
  title: string;
  description: string | null;
  sellerType: string;
  productCategory: string;
  priceText: string | null;
  approximateArea: string | null;
  latitude: number | null;
  longitude: number | null;
  isLocationExact: boolean;
  isVerified: boolean;
  isContactAvailable: boolean;
  monetizationType: string;
  photoUrls: string[];
}
