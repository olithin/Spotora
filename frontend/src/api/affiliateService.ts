import client from './client';
import type { ApiResponse, AffiliateOfferDto } from '../types';

export const affiliateService = {
  getByCitySlug: (citySlug: string) =>
    client
      .get<ApiResponse<AffiliateOfferDto[]>>('/affiliate-offers', { params: { citySlug } })
      .then((r) => r.data),
};
