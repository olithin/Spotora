import { expect, type APIResponse } from '@playwright/test';

export async function expectSuccessResponse(response: APIResponse, expectedStatus = 200): Promise<void> {
  expect(response.status()).toBe(expectedStatus);
  const body = await response.json();
  expect(body.success).toBe(true);
}

export async function expectErrorResponse(response: APIResponse, expectedStatus: number): Promise<void> {
  expect(response.status()).toBe(expectedStatus);
  const body = await response.json();
  expect(body.success).toBe(false);
}
