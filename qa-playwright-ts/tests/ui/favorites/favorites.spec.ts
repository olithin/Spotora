import { test, expect } from '../../../src/fixtures';

test.describe('Spotora Favorites @ui @favorites @regression', () => {
  test('Signed-in user opens Favorites @smoke', async ({ page, favoritesPage }) => {
    await favoritesPage.open();

    await test.step('Assert favorites heading', async () => {
      await expect(favoritesPage.heading()).toBeVisible();
    });

    await test.step('Assert not blocked by auth empty state', async () => {
      await expect(page.getByText('Sign in to see your favorites')).toHaveCount(0);
    });
  });

  test.describe('Guest behavior', () => {
    test.use({ storageState: { cookies: [], origins: [] } });

    test('Guest sees sign-in prompt on Favorites @regression', async ({ page, favoritesPage }) => {
      await favoritesPage.open();

      await test.step('Assert protected empty state copy', async () => {
        await expect(page.getByText('Sign in to see your favorites')).toBeVisible();
        await expect(favoritesPage.emptyState()).toBeVisible();
      });
    });
  });
});
