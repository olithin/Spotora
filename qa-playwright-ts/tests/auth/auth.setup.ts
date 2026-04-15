import { test as setup } from '@playwright/test';
import * as path from 'path';
import { requireTestCredentials } from '../../src/config/env';
import { LoginPage } from '../../src/pages/login.page';

const authFile = path.join(__dirname, '..', '..', 'playwright', '.auth', 'user.json');

setup('persist Spotora user session @auth @smoke', async ({ page }) => {
  const { email, password } = requireTestCredentials();
  const loginPage = new LoginPage(page);

  await setup.step('Open login', () => loginPage.goto());
  await setup.step('Sign in', () => loginPage.signInWithCredentials(email, password));
  await setup.step('Wait for city redirect', () => page.waitForURL(/\/cities\/.+/));

  await page.context().storageState({ path: authFile });
});
