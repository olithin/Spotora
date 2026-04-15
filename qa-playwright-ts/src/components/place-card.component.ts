import type { Page } from '@playwright/test';
import { placeCardTestId } from '../constants/testIds';

export class PlaceCard {
  constructor(private readonly page: Page) {}

  byPlaceId(placeId: string) {
    return this.page.getByTestId(placeCardTestId(placeId));
  }

  first() {
    return this.page.locator('[data-testid^="place-card-"]').first();
  }
}
