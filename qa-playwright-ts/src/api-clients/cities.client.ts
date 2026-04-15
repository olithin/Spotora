import { API } from '../constants/endpoints.js';
import { BaseApiClient } from './base.client.js';

export class CitiesApiClient extends BaseApiClient {
  async getAll() {
    return this.get(API.CITIES.LIST);
  }

  async getBySlug(slug: string) {
    return this.get(API.CITIES.BY_SLUG(slug));
  }
}
