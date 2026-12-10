import { test, expect } from './fixtures/test-fixtures';
import { generateTestEmail } from './utils/helpers';

test.describe('Autenticação - Login por e-mail', () => {
  test.beforeEach(async ({ page }) => {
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
    await loginPage.emailInput.blur();
    await loginPage.expectErrorMessage('Formato de e-mail inválido');
  });

  test('Deve exigir preenchimento do e-mail', async ({ loginPage }) => {
    await loginPage.goto();
    await loginPage.emailInput.focus();
    await loginPage.emailInput.blur();
    await loginPage.expectErrorMessage('Informe seu endereço de e-mail');
  });

  test('Deve prevenir múltiplos envios durante carregamento', async ({ loginPage }) => {
    await loginPage.goto();
    await loginPage.fillEmail(generateTestEmail());
    await loginPage.emailInput.blur();
    await loginPage.emailInput.press('Enter');
    await loginPage.expectLoading();
    const sendingButton = loginPage.page.getByRole('button', { name: 'Enviando...' });
    await expect(sendingButton).toBeDisabled();
  });

  test.describe('Fluxo com código válido (simulado)', () => {
    test.use({ storageState: { cookies: [], origins: [] } });

    test('Deve navegar para etapa de código após solicitação', async ({ page, loginPage }) => {
      await loginPage.goto();
      await loginPage.page.waitForTimeout(1000);
      const testEmail = generateTestEmail();
      await loginPage.requestCode(testEmail);
      await loginPage.expectOnCodeStep();
      await expect(loginPage.codeInputs[0]).toBeVisible();
      await expect(loginPage.verifyButton).toBeVisible();
      await expect(loginPage.backToEmailLink).toBeVisible();
    });

    test('Deve permitir voltar para etapa de e-mail', async ({ loginPage }) => {
      await loginPage.goto();
      await loginPage.page.waitForTimeout(1000);
      const testEmail = generateTestEmail();
      await loginPage.requestCode(testEmail);
      await loginPage.clickBackToEmail();
      await loginPage.expectOnEmailStep();
    });

    test('Deve validar código de 6 dígitos', async ({ loginPage }) => {
      await loginPage.goto();
      await loginPage.page.waitForTimeout(1000);
      const testEmail = generateTestEmail();
      await loginPage.requestCode(testEmail);
      await loginPage.fillCode('12345');
      await expect(loginPage.verifyButton).toBeDisabled();
    });

    test('Deve aceitar 6 dígitos no formulário de código', async ({ loginPage }) => {
      await loginPage.goto();
      await loginPage.page.waitForTimeout(1000);
      const testEmail = generateTestEmail();
      await loginPage.requestCode(testEmail);
      await loginPage.fillCode('123456');
      await expect(loginPage.codeInputs[5]).toHaveValue('6');
    });

    test('Deve mostrar cooldown de reenvio', async ({ loginPage }) => {
      await loginPage.goto();
      await loginPage.page.waitForTimeout(1000);
      const testEmail = generateTestEmail();
      await loginPage.requestCode(testEmail);
      await loginPage.expectResendCooldown(60);
    });
  });

  test.describe('Acessibilidade e navegação por teclado', () => {
    test('Deve navegar por Tab entre campos', async ({ loginPage }) => {
      await loginPage.goto();
      await loginPage.fillEmail(generateTestEmail());
      await loginPage.emailInput.blur();
      await loginPage.emailInput.focus();
      await loginPage.page.keyboard.press('Tab');
      await expect(loginPage.sendCodeButton).toBeFocused();
    });

    test('Deve navegar entre inputs de código com setas', async ({ loginPage }) => {
      await loginPage.goto();
      await loginPage.page.waitForTimeout(1000);
      const testEmail = generateTestEmail();
      await loginPage.requestCode(testEmail);
      await loginPage.codeInputs[0].focus();
      await loginPage.page.keyboard.press('ArrowRight');
      await expect(loginPage.codeInputs[1]).toBeFocused();
    });
  });
});
