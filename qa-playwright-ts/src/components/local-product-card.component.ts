import type { Page } from '@playwright/test';
import { localProductCardTestId } from '../constants/testIds';

export class LocalProductCard {
  constructor(private readonly page: Page) {}

  byProductId(productId: string) {
    return this.page.getByTestId(localProductCardTestId(productId));
  }

  first() {
    return this.page.locator('[data-testid^="local-product-card-"]').first();
  }
}
