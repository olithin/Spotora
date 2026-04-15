import type { APIResponse } from '@playwright/test';

export async function parseJson<T>(response: APIResponse): Promise<T> {
  const text = await response.text();
  if (!text) return undefined as T;
  return JSON.parse(text) as T;
}
