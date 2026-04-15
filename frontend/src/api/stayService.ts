import client from './client';
import type { ApiResponse, PagedResult, StayDto } from '../types';

export const stayService = {
  getByCitySlug: (citySlug: string) =>
    client
      .get<ApiResponse<PagedResult<StayDto>>>('/stays', { params: { citySlug } })
      .then((r) => ({ ...r.data, data: r.data.data.items })),
};
