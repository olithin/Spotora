import client from './client';
import type { ApiResponse, CityDto } from '../types';

export const cityService = {
  getAll: () =>
    client.get<ApiResponse<CityDto[]>>('/cities').then((r) => r.data),

  getBySlug: (slug: string) =>
    client.get<ApiResponse<CityDto>>(`/cities/${slug}`).then((r) => r.data),
};
