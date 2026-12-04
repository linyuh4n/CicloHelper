import { Page, Locator, expect } from '@playwright/test';

export class HomePage {
  readonly page: Page;
  readonly header: Locator;
  readonly loginButton: Locator;
  readonly healthCheckSection: Locator;
  readonly featuresSection: Locator;

  constructor(page: Page) {
    this.page = page;
    this.header = page.locator('header');
    this.loginButton = page.getByRole('button', { name: 'Entrar' });
    this.healthCheckSection = page.locator('section', { hasText: 'Status do Sistema' });
    this.featuresSection = page.locator('section', { hasText: 'Funcionalidades' });
  }

  async goto() {
    await this.page.goto('/');
    await expect(this.header).toBeVisible();
  }

  async clickLogin() {
    await this.loginButton.click();
  }

  async expectHealthCheckVisible() {
    await expect(this.healthCheckSection).toBeVisible();
  }

  async expectFeaturesVisible() {
    await expect(this.featuresSection).toBeVisible();
  }

  async expectLoggedInUser(email: string) {
    await expect(this.page.getByText(email)).toBeVisible();
  }
}
