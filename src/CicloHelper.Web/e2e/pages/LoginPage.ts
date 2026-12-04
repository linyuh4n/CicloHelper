import { Page, Locator, expect } from '@playwright/test';

export class LoginPage {
  readonly page: Page;
  readonly emailInput: Locator;
  readonly sendCodeButton: Locator;
  readonly codeInputs: Locator[];
  readonly verifyButton: Locator;
  readonly backToEmailLink: Locator;
  readonly resendCodeButton: Locator;
  readonly errorMessage: Locator;
  readonly loadingSpinner: Locator;
  readonly modal: Locator;
  readonly closeButton: Locator;

  constructor(page: Page) {
    this.page = page;
    this.emailInput = page.getByLabel('E-mail');
    this.sendCodeButton = page.getByRole('button', { name: 'Enviar código' });
    this.codeInputs = [
      page.locator('input[inputmode=\"numeric\"]').nth(0),
      page.locator('input[inputmode=\"numeric\"]').nth(1),
      page.locator('input[inputmode=\"numeric\"]').nth(2),
      page.locator('input[inputmode=\"numeric\"]').nth(3),
      page.locator('input[inputmode=\"numeric\"]').nth(4),
      page.locator('input[inputmode=\"numeric\"]').nth(5),
    ];
    this.verifyButton = page.getByRole('button', { name: 'Confirmar código' });
    this.backToEmailLink = page.getByRole('button', { name: 'Alterar e-mail' });
    this.resendCodeButton = page.getByRole('button', { name: 'Reenviar código' });
    this.errorMessage = page.locator('[role=\"alert\"]').first();
    this.loadingSpinner = page.locator('.animate-spin');
    this.modal = page.locator('.max-w-md.w-full');
    this.closeButton = page.getByRole('button', { name: 'Fechar' });
  }

  async goto() {
    await this.page.goto('/');
    await this.page.getByRole('button', { name: 'Entrar' }).click();
    await expect(this.modal).toBeVisible();
  }

  async fillEmail(email: string) {
    await this.emailInput.fill(email);
  }

  async clickSendCode() {
    await this.sendCodeButton.click();
  }

  async requestCode(email: string) {
    await this.fillEmail(email);
    await this.clickSendCode();
  }

  async fillCode(code: string) {
    for (let i = 0; i < code.length && i < 6; i++) {
      await this.codeInputs[i].fill(code[i]);
    }
  }

  async clickVerify() {
    await this.verifyButton.click();
  }

  async clickBackToEmail() {
    await this.backToEmailLink.click();
  }

  async clickResendCode() {
    await this.resendCodeButton.click();
  }

  async closeModal() {
    await this.closeButton.click();
  }

  async expectErrorMessage(message: string) {
    await expect(this.errorMessage).toContainText(message);
  }

  async expectNoError() {
    await expect(this.errorMessage).not.toBeVisible();
  }

  async expectLoading() {
    await expect(this.loadingSpinner).toBeVisible();
  }

  async expectNotLoading() {
    await expect(this.loadingSpinner).not.toBeVisible();
  }

  async expectOnCodeStep() {
    await expect(this.page.getByRole('heading', { name: 'Verificar seu e-mail' })).toBeVisible();
  }

  async expectOnEmailStep() {
    await expect(this.page.getByRole('heading', { name: 'Entrar no CicloHelper' })).toBeVisible();
  }

  async expectResendCooldown(seconds: number) {
    await expect(this.page.getByText(new RegExp('Reenviar código em.*' + seconds + 's'))).toBeVisible();
  }

  async expectCanResend() {
    await expect(this.resendCodeButton).toBeVisible();
  }
}
