import { Page } from '@playwright/test';

export function generateTestEmail(): string {
  const timestamp = Date.now();
  const random = Math.random().toString(36).substring(2, 8);
  return 'test-' + timestamp + '-' + random + '@ciclohelper.test';
}

export async function waitForNetworkIdle(page: Page, timeout = 5000) {
  await page.waitForLoadState('networkidle', { timeout });
}

export async function takeScreenshot(page: Page, name: string) {
  await page.screenshot({ path: 'test-results/screenshots/' + name + '-' + Date.now() + '.png', fullPage: true });
}

export const TEST_TIMEOUTS = {
  short: 5000,
  medium: 15000,
  long: 30000,
  api: 10000,
};

export const VIEWPORTS = {
  desktop: { width: 1440, height: 900 },
  tablet: { width: 768, height: 1024 },
  mobile: { width: 390, height: 844 },
  mobileCompact: { width: 320, height: 700 },
} as const;

export type ViewportName = keyof typeof VIEWPORTS;

export function getViewport(name: ViewportName) {
  return VIEWPORTS[name];
}
