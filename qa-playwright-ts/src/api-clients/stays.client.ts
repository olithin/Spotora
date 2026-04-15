import { API } from '../constants/endpoints.js';
import { BaseApiClient } from './base.client.js';

export class StaysApiClient extends BaseApiClient {
  async getByCitySlug(citySlug: string) {
    return this.get(API.STAYS.LIST, { citySlug });
  }
}
