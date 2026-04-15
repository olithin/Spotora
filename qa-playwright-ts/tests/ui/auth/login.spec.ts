import { test, expect } from '../../../src/fixtures';
import { requireTestCredentials } from '../../../src/config/env';

test.describe('Spotora login @ui @auth', () => {
  test.use({ storageState: { cookies: [], origins: [] } });

  test('User can sign in with valid credentials @smoke @regression', async ({ page, loginPage }) => {
    const { email, password } = requireTestCredentials();

    await test.step('Arrange — open Sign In', () => loginPage.goto());

    await test.step('Act — submit credentials', () => loginPage.signInWithCredentials(email, password));

    await test.step('Assert — redirected into a city route', async () => {
      await expect(page).toHaveURL(/\/cities\/.+/);
    });
  });
});
