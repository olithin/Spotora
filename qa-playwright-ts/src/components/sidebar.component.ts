import type { Page } from '@playwright/test';
import { TestIds } from '../constants/testIds';

export class Sidebar {
  constructor(private readonly page: Page) {}

  root() {
    return this.page.getByTestId(TestIds.sidebar);
  }

  navDiscover() {
    return this.page.getByTestId(TestIds.navDiscover);
  }

  navStay() {
    return this.page.getByTestId(TestIds.navStay);
  }

  navBuyLocal() {
    return this.page.getByTestId(TestIds.navBuyLocal);
  }

  navDashboard() {
    return this.page.getByTestId(TestIds.navDashboard);
  }

  navFavorites() {
    return this.page.getByTestId(TestIds.navFavorites);
  }

  navLogin() {
    return this.page.getByTestId(TestIds.navLogin);
  }

  async goToDiscover(): Promise<void> {
    await this.navDiscover().click();
  }

  async goToStay(): Promise<void> {
    await this.navStay().click();
  }

  async goToBuyLocal(): Promise<void> {
    await this.navBuyLocal().click();
  }

  async goToFavorites(): Promise<void> {
    await this.navFavorites().click();
  }
}
