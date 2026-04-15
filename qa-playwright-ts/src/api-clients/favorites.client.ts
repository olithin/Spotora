import { API } from '../constants/endpoints.js';
import type { CreateFavoriteRequest } from '../types/requests.js';
import { BaseApiClient } from './base.client.js';

export class FavoritesApiClient extends BaseApiClient {
  async getMyFavorites() {
    return this.get(API.FAVORITES.MY_LIST);
  }

  async create(data: CreateFavoriteRequest) {
    return this.post(API.FAVORITES.CREATE, data);
  }
}
