import { test, expect } from './fixtures/test-fixtures';

test.describe('Navegação e Rotas', () => {
  test('Página inicial deve carregar', async ({ homePage }) => {
    await homePage.goto();
    await homePage.expectFeaturesVisible();
    await homePage.expectHealthCheckVisible();
  });

  test('Deve navegar para tela de login', async ({ homePage, loginPage }) => {
    await homePage.goto();
    await homePage.clickLogin();
    await loginPage.expectOnEmailStep();
  });

  test('Deve fechar modal de login e voltar para home', async ({ page, homePage, loginPage }) => {
    await homePage.goto();
    await homePage.clickLogin();
    await loginPage.expectOnEmailStep();
    await loginPage.closeModal();
    await expect(loginPage.modal).not.toBeVisible();
    await homePage.expectFeaturesVisible();
  });

  test('Rota /dashboard deve carregar (mostra erro se não autenticado)', async ({ page }) => {
    await page.goto('/dashboard');
    // Page loads but components will show auth error
    await expect(page.locator('h1')).toContainText('Dashboard');
  });

  test('Rota /menstrual-tracking - carregar rota', async ({ page }) => {
    const response = await page.goto('/menstrual-tracking', { waitUntil: 'networkidle' });
    expect(response?.status()).toBe(200);
  });

  test('Health check da API deve ser exibido na home', async ({ page }) => {
    await page.goto('/');
    await expect(page.locator('text=Status do Sistema')).toBeVisible();
    // Wait for health check to complete
    await expect(page.locator('.animate-spin').first()).not.toBeVisible({ timeout: 15000 });
  });
});
