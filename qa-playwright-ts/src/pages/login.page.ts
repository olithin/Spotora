import type { Page } from '@playwright/test';
import { Routes } from '../constants/routes';
import { TestIds } from '../constants/testIds';

export class LoginPage {
  constructor(private readonly page: Page) {}

  async goto(): Promise<void> {
    await this.page.goto(Routes.login());
  }

  async fillCredentials(email: string, password: string): Promise<void> {
    await this.page.getByTestId(TestIds.loginEmail).fill(email);
    await this.page.getByTestId(TestIds.loginPassword).fill(password);
  }

  async submit(): Promise<void> {
    await this.page.getByTestId(TestIds.loginSubmit).click();
  }

  async signInWithCredentials(email: string, password: string): Promise<void> {
    await this.fillCredentials(email, password);
    await this.submit();
  }
}
