import type { Page } from '@playwright/test';
import { Routes } from '../constants/routes';
import { TestIds } from '../constants/testIds';

export class DashboardPage {
  constructor(private readonly page: Page) {}

  async open(citySlug: string): Promise<void> {
    await this.page.goto(Routes.cityDashboard(citySlug));
  }

  heroExploreButton() {
    return this.page.getByTestId(TestIds.heroExplore);
  }

  heroBuyLocalButton() {
    return this.page.getByTestId(TestIds.heroBuyLocal);
  }
}
