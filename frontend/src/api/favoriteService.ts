import client from './client';
import type { ApiResponse, FavoriteDto, CreateFavoriteRequest } from '../types';

export const favoriteService = {
  getMine: () =>
    client.get<ApiResponse<FavoriteDto[]>>('/me/favorites').then((r) => r.data),

  create: (data: CreateFavoriteRequest) =>
    client.post<ApiResponse<FavoriteDto>>('/favorites', data).then((r) => r.data),
};
