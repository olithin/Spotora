import { test, expect } from '@playwright/test';
import { createApiClients } from '../../../src/fixtures';
import { buildLoginRequest } from '../../../src/data';
import { requireTestCredentials } from '../../../src/config/env';
import { parseJson } from '../../../src/utils/parseJson';
import { expectFailureEnvelope, expectSuccessEnvelope } from '../../../src/assertions/apiEnvelope';
import type { ApiEnvelope, AuthResponseBody } from '../../../src/types';

test.describe('Spotora Auth API @api @auth', () => {
  test('Login with valid credentials @smoke @regression', async ({ request }) => {
    const clients = createApiClients(request);
    const { email, password } = requireTestCredentials();

    const res = await clients.auth.login(buildLoginRequest(email, password));

    await test.step('Assert HTTP 200', () => expect(res.status()).toBe(200));

    const body = await parseJson<ApiEnvelope<AuthResponseBody>>(res);
    await test.step('Assert envelope and token', () => {
      expectSuccessEnvelope(body);
      expect(body.data?.token).toBeTruthy();
      expect(body.data?.email).toBe(email);
    });
  });

  test('Login with invalid credentials @regression', async ({ request }) => {
    const clients = createApiClients(request);

    const res = await clients.auth.login(
      buildLoginRequest('not-a-real-user@spotora.test', 'WrongPassword!123'),
    );

    await test.step('Assert HTTP 401', () => expect(res.status()).toBe(401));

    const body = await parseJson<ApiEnvelope>(res);
    await test.step('Assert failure envelope', () => {
      expectFailureEnvelope(body);
      expect(body.message ?? '').toMatch(/invalid|password/i);
    });
  });
});
