import { API } from '../constants/endpoints.js';
import { BaseApiClient } from './base.client.js';

export class PlacesApiClient extends BaseApiClient {
  async getByCitySlug(citySlug: string) {
    return this.get(API.PLACES.LIST, { citySlug });
  }

  async getById(id: string) {
    return this.get(API.PLACES.BY_ID(id));
  }
}
