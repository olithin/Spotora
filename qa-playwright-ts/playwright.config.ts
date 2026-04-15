import { defineConfig, devices } from '@playwright/test';
import * as dotenv from 'dotenv';
import * as path from 'path';

dotenv.config({ path: path.resolve(__dirname, '.env') });

const isCI = process.env.CI === 'true';
const headless = process.env.HEADLESS !== 'false';

// HTML report open mode: do not use `isCI` here — IDEs often set CI=true, and dotenv
// does not override existing env vars, so .env CI=false would be ignored.
// Opt out: PLAYWRIGHT_HTML_OPEN=never | on-failure | always
function htmlReportOpen(): 'always' | 'never' | 'on-failure' {
  const explicit = process.env.PLAYWRIGHT_HTML_OPEN;
  if (explicit === 'never' || explicit === 'on-failure' || explicit === 'always') {
    return explicit;
  }
  const pipeline =
    process.env.GITHUB_ACTIONS === 'true' || process.env.TF_BUILD === 'True';
  return pipeline ? 'never' : 'always';
}

const baseURL = process.env.BASE_URL;
const apiBaseURL = process.env.API_BASE_URL;

const userAuthFile = path.join(__dirname, 'playwright', '.auth', 'user.json');

export default defineConfig({
  globalTeardown: path.join(__dirname, 'global-teardown.ts'),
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
    ['html', { open: htmlReportOpen(), outputFolder: 'playwright-report' }],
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
