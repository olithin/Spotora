import { expect } from '@playwright/test';
import type { ApiEnvelope } from '../types';

/** Asserts a Spotora-style JSON envelope; keep detailed checks in the test when needed. */
export function expectSuccessEnvelope<T>(body: ApiEnvelope<T>): void {
  expect(body.success, body.message ?? JSON.stringify(body)).toBe(true);
  expect(body.data).toBeDefined();
}

export function expectFailureEnvelope(body: ApiEnvelope): void {
  expect(body.success).toBe(false);
}
