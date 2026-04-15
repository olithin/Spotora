/**
 * Resolved environment for Spotora automation.
 * Values come from process.env (loaded via dotenv in playwright.config.ts).
 */
export const env = {
  baseURL: process.env.BASE_URL ?? 'http://localhost:5173',
  apiBaseURL: process.env.API_BASE_URL ?? 'http://localhost:5000',
  testEmail: process.env.TEST_EMAIL ?? '',
  testPassword: process.env.TEST_PASSWORD ?? '',
  adminEmail: process.env.ADMIN_EMAIL ?? process.env.TEST_EMAIL ?? '',
  adminPassword: process.env.ADMIN_PASSWORD ?? process.env.TEST_PASSWORD ?? '',
  isCI: process.env.CI === 'true',
} as const;

export function requireTestCredentials(): { email: string; password: string } {
  const email = env.testEmail;
  const password = env.testPassword;
  if (!email || !password) {
    throw new Error('TEST_EMAIL and TEST_PASSWORD must be set (see .env.example).');
  }
  return { email, password };
}
