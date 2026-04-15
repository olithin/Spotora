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

export interface LocalProductDetailDto {
  id: string;
  citySlug: string;
  title: string;
  description: string | null;
  sellerType: string;
  productCategory: string;
  priceText: string | null;
  approximateArea: string | null;
  addressText: string | null;
  latitude: number | null;
  longitude: number | null;
  isLocationExact: boolean;
  isVerified: boolean;
  isContactAvailable: boolean;
  requiresLeadRequest: boolean;
  monetizationType: string;
  contactPhone: string | null;
  whatsApp: string | null;
  facebookUrl: string | null;
  instagramUrl: string | null;
  availabilityNotes: string | null;
  photoUrls: string[];
  createdAt: string;
}
