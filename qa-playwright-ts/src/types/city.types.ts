export interface CityDto {
  id: string;
  name: string;
  slug: string;
  country: string;
  description: string | null;
  heroImageUrl: string | null;
}

export interface CityDetailDto extends CityDto {
  placeCount: number;
  localProductCount: number;
}
