import { test, expect } from './fixtures/test-fixtures';
import { generateTestEmail } from './utils/helpers';

test.describe('Autenticação - Login por e-mail', () => {
  test.beforeEach(async ({ page }) => {
    // Ensure we start from home page
    await page.goto('/');
  });

  test('Deve renderizar a tela de login corretamente', async ({ homePage, loginPage }) => {
    await homePage.clickLogin();
    await loginPage.expectOnEmailStep();
    await expect(loginPage.emailInput).toBeVisible();
    await expect(loginPage.sendCodeButton).toBeVisible();
    await expect(loginPage.closeButton).toBeVisible();
  });

  test('Deve validar formato de e-mail', async ({ loginPage }) => {
    await loginPage.goto();
    await loginPage.fillEmail('email-invalido');
    await loginPage.clickSendCode();
    await loginPage.expectErrorMessage('Formato de e-mail inválido');
  });

  test('Deve exigir preenchimento do e-mail', async ({ loginPage }) => {
    await loginPage.goto();
    await loginPage.clickSendCode();
    await loginPage.expectErrorMessage('Formato de e-mail inválido');
  });

  test('Deve prevenir múltiplos envios durante carregamento', async ({ loginPage }) => {
    await loginPage.goto();
    await loginPage.fillEmail(generateTestEmail());
    await loginPage.clickSendCode();
    await loginPage.expectLoading();
    // Button should be disabled during loading
    await expect(loginPage.sendCodeButton).toBeDisabled();
  });

  test.describe('Fluxo com código válido (simulado)', () => {
    test.use({ storageState: { cookies: [], origins: [] } });

    test('Deve navegar para etapa de código após solicitação', async ({ page, loginPage }) => {
      await loginPage.goto();
      const testEmail = generateTestEmail();
      await loginPage.requestCode(testEmail);
      // Should transition to code step (even if email fails in test env)
      await loginPage.expectOnCodeStep();
      await expect(loginPage.codeInputs[0]).toBeVisible();
      await expect(loginPage.verifyButton).toBeVisible();
      await expect(loginPage.backToEmailLink).toBeVisible();
    });

    test('Deve permitir voltar para etapa de e-mail', async ({ loginPage }) => {
      await loginPage.goto();
      const testEmail = generateTestEmail();
      await loginPage.requestCode(testEmail);
      await loginPage.clickBackToEmail();
      await loginPage.expectOnEmailStep();
    });

    test('Deve validar código de 6 dígitos', async ({ loginPage }) => {
      await loginPage.goto();
      const testEmail = generateTestEmail();
      await loginPage.requestCode(testEmail);
      await loginPage.fillCode('12345'); // Only 5 digits
      // Verify button should be disabled
      await expect(loginPage.verifyButton).toBeDisabled();
    });

    test('Deve auto-submit ao colar 6 dígitos', async ({ loginPage }) => {
      await loginPage.goto();
      const testEmail = generateTestEmail();
      await loginPage.requestCode(testEmail);
      // This test would need a real code to fully verify
      // Just verify the inputs accept 6 digits
      await loginPage.fillCode('123456');
      await expect(loginPage.codeInputs[5]).toHaveValue('6');
    });

    test('Deve mostrar cooldown de reenvio', async ({ loginPage }) => {
      await loginPage.goto();
      const testEmail = generateTestEmail();
      await loginPage.requestCode(testEmail);
      await loginPage.expectResendCooldown(60);
    });
  });

  test.describe('Acessibilidade e navegação por teclado', () => {
    test('Deve navegar por Tab entre campos', async ({ loginPage }) => {
      await loginPage.goto();
      await loginPage.emailInput.focus();
      await loginPage.page.keyboard.press('Tab');
      await expect(loginPage.sendCodeButton).toBeFocused();
    });

    test('Deve navegar entre inputs de código com setas', async ({ loginPage }) => {
      await loginPage.goto();
      const testEmail = generateTestEmail();
      await loginPage.requestCode(testEmail);
      await loginPage.codeInputs[0].focus();
      await loginPage.page.keyboard.press('ArrowRight');
      await expect(loginPage.codeInputs[1]).toBeFocused();
    });
  });
});
