import { defineConfig, devices } from '@playwright/test';
import * as dotenv from 'dotenv';
import * as path from 'path';

dotenv.config({ path: path.resolve(__dirname, '.env') });

const isCI = process.env.CI === 'true';
const headless = process.env.HEADLESS !== 'false';

const baseURL = process.env.BASE_URL ?? 'http://localhost:5173';
const apiBaseURL = process.env.API_BASE_URL ?? 'http://localhost:5000';

const userAuthFile = path.join(__dirname, 'playwright', '.auth', 'user.json');

export default defineConfig({
  testDir: './tests',
  outputDir: 'test-results',
  fullyParallel: true,
  forbidOnly: isCI,
  retries: isCI ? 2 : 0,
  workers: isCI ? 2 : undefined,
  timeout: 60_000,
  expect: { timeout: 15_000 },
  reporter: [
    ['list'],
    ['html', { open: 'never', outputFolder: 'playwright-report' }],
    ['json', { outputFile: 'test-results/results.json' }],
  ],
  use: {
    baseURL,
    trace: isCI ? 'on-first-retry' : 'retain-on-failure',
    screenshot: 'only-on-failure',
    video: isCI ? 'off' : 'retain-on-failure',
    headless,
    actionTimeout: 15_000,
    navigationTimeout: 30_000,
  },
  projects: [
    {
      name: 'setup',
      testMatch: /auth\.setup\.ts/,
      use: { baseURL },
    },
    {
      name: 'chromium',
      dependencies: ['setup'],
      testIgnore: [/tests\/api\//, /auth\.setup\.ts/],
      use: {
        ...devices['Desktop Chrome'],
        baseURL,
        storageState: userAuthFile,
      },
    },
    {
      name: 'firefox-smoke',
      dependencies: ['setup'],
      testDir: './tests/ui',
      grep: /@smoke/,
      use: {
        ...devices['Desktop Firefox'],
        baseURL,
        storageState: userAuthFile,
      },
    },
    {
      name: 'webkit-smoke',
      dependencies: ['setup'],
      testDir: './tests/ui',
      grep: /@smoke/,
      use: {
        ...devices['Desktop Safari'],
        baseURL,
        storageState: userAuthFile,
      },
    },
    {
      name: 'api',
      testMatch: /tests\/api\/.*\.spec\.ts/,
      use: {
        baseURL: apiBaseURL,
        extraHTTPHeaders: { Accept: 'application/json' },
      },
    },
  ],
});
