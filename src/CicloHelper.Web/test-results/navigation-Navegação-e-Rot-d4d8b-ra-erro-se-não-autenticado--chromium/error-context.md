# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: navigation.spec.ts >> Navegação e Rotas >> Rota /dashboard deve carregar (mostra erro se não autenticado)
- Location: e2e\navigation.spec.ts:25:3

# Error details

```
Error: expect(locator).toContainText(expected) failed

Locator: locator('h1')
Expected substring: "Dashboard"
Received string:    "Acompanhe seu ciclo com inteligência e cuidado"
Timeout: 5000ms

Call log:
  - Expect "toContainText" locator('h1') with timeout 5000ms
  - waiting for locator('h1')
    12 × locator resolved to <h1 class="text-4xl sm:text-5xl lg:text-6xl font-bold text-gray-900 tracking-tight mb-6">…</h1>
       - unexpected value "Acompanhe seu ciclo com inteligência e cuidado"

```

```yaml
- heading "Acompanhe seu ciclo com inteligência e cuidado" [level=1]
```

# Test source

```ts
  1  | import { test, expect } from './fixtures/test-fixtures';
  2  | 
  3  | test.describe('Navegação e Rotas', () => {
  4  |   test('Página inicial deve carregar', async ({ homePage }) => {
  5  |     await homePage.goto();
  6  |     await homePage.expectFeaturesVisible();
  7  |     await homePage.expectHealthCheckVisible();
  8  |   });
  9  | 
  10 |   test('Deve navegar para tela de login', async ({ homePage, loginPage }) => {
  11 |     await homePage.goto();
  12 |     await homePage.clickLogin();
  13 |     await loginPage.expectOnEmailStep();
  14 |   });
  15 | 
  16 |   test('Deve fechar modal de login e voltar para home', async ({ page, homePage, loginPage }) => {
  17 |     await homePage.goto();
  18 |     await homePage.clickLogin();
  19 |     await loginPage.expectOnEmailStep();
  20 |     await loginPage.closeModal();
  21 |     await expect(loginPage.modal).not.toBeVisible();
  22 |     await homePage.expectFeaturesVisible();
  23 |   });
  24 | 
  25 |   test('Rota /dashboard deve carregar (mostra erro se não autenticado)', async ({ page }) => {
  26 |     await page.goto('/dashboard');
  27 |     // Page loads but components will show auth error
> 28 |     await expect(page.locator('h1')).toContainText('Dashboard');
     |                                      ^ Error: expect(locator).toContainText(expected) failed
  29 |   });
  30 | 
  31 |   test('Rota /menstrual-tracking - carregar rota', async ({ page }) => {
  32 |     const response = await page.goto('/menstrual-tracking', { waitUntil: 'networkidle' });
  33 |     expect(response?.status()).toBe(200);
  34 |   });
  35 | 
  36 |   test('Health check da API deve ser exibido na home', async ({ page }) => {
  37 |     await page.goto('/');
  38 |     await expect(page.locator('text=Status do Sistema')).toBeVisible();
  39 |     // Wait for health check to complete
  40 |     await expect(page.locator('.animate-spin').first()).not.toBeVisible({ timeout: 15000 });
  41 |   });
  42 | });
  43 | 
```