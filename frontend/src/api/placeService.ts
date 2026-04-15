import client from './client';
import type { ApiResponse, PagedResult, PlaceDto, PlaceDetailDto } from '../types';

export const placeService = {
  getByCitySlug: (citySlug: string) =>
    client
      .get<ApiResponse<PagedResult<PlaceDto>>>('/places', { params: { citySlug } })
      .then((r) => ({ ...r.data, data: r.data.data.items })),

  getById: (id: string) =>
    client.get<ApiResponse<PlaceDetailDto>>(`/places/${id}`).then((r) => r.data),
};
