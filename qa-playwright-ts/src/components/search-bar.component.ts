import type { Page } from '@playwright/test';
import { TestIds } from '../constants/testIds';

export class SearchBar {
  constructor(private readonly page: Page) {}

  input() {
    return this.page.getByTestId(TestIds.searchInput);
  }

  async search(text: string): Promise<void> {
    await this.input().fill(text);
  }
}
