import type { Page } from '@playwright/test';
import { TestIds } from '../constants/testIds';

export class CitySwitcher {
  constructor(private readonly page: Page) {}

  root() {
    return this.page.getByTestId(TestIds.citySwitcher);
  }

  select() {
    return this.root().getByLabel('Select city');
  }

  async selectBySlug(slug: string): Promise<void> {
    await this.select().selectOption(slug);
  }
}
