import client from './client';
import type { ApiResponse, PagedResult, LocalProductDto, LocalProductDetailDto } from '../types';

export const localProductService = {
  getByCitySlug: (citySlug: string) =>
    client
      .get<ApiResponse<PagedResult<LocalProductDto>>>('/local-products', { params: { citySlug } })
      .then((r) => ({ ...r.data, data: r.data.data.items })),

  getById: (id: string) =>
    client
      .get<ApiResponse<LocalProductDetailDto>>(`/local-products/${id}`)
      .then((r) => r.data),
};
