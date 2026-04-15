import { API } from '../constants/endpoints.js';
import { BaseApiClient } from './base.client.js';

export class LocalProductsApiClient extends BaseApiClient {
  async getByCitySlug(citySlug: string) {
    return this.get(API.LOCAL_PRODUCTS.LIST, { citySlug });
  }

  async getById(id: string) {
    return this.get(API.LOCAL_PRODUCTS.BY_ID(id));
  }
}
