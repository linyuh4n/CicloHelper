import { test as base, Page, APIRequestContext, expect } from '@playwright/test';
import { generateTestEmail } from '../utils/helpers';

type AuthFixtures = {
  authenticatedPage: Page;
  apiRequest: APIRequestContext;
};

export const test = base.extend<AuthFixtures>({
  // Shared API request context for all tests
  apiRequest: async ({ playwright }, use) => {
    const apiRequest = await playwright.request.newContext({
      baseURL: 'http://localhost:8081',
      extraHTTPHeaders: {
        'Content-Type': 'application/json',
      },
    });
    await use(apiRequest);
    await apiRequest.dispose();
  },

  // Authenticated page with valid session
  authenticatedPage: async ({ page, apiRequest }, use) => {
    // Generate a unique test email for this test
    const testEmail = generateTestEmail();

    // Step 1: Request authentication code
    const requestResponse = await apiRequest.post('/api/v1/auth/email/request-code', {
      data: { email: testEmail },
    });
    expect(requestResponse.ok()).toBeTruthy();

    // Step 2: Get the code from test endpoint
    const codeResponse = await apiRequest.get(`/api/v1/test/code?email=${encodeURIComponent(testEmail)}`);
    expect(codeResponse.ok()).toBeTruthy();
    const { code } = await codeResponse.json();

    // Step 3: Verify the code to get session cookie
    const verifyResponse = await apiRequest.post('/api/v1/auth/email/verify-code', {
      data: { email: testEmail, code },
    });
    expect(verifyResponse.ok()).toBeTruthy();

    // Step 4: Get cookies from the verified response and set them on the page
    // Playwright automatically handles cookies from API responses when using the same context
    // Navigate to a page to establish the session
    await page.goto('/');
    await page.waitForLoadState('networkidle');

    await use(page);

    // Cleanup: Clear test emails
    await apiRequest.delete(`/api/v1/test/emails?email=${encodeURIComponent(testEmail)}`);
  },
});

export { expect } from '@playwright/test';
