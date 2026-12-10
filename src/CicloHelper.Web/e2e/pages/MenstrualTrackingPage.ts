import { Page, Locator, expect } from '@playwright/test';

export class MenstrualTrackingPage {
  readonly page: Page;
  readonly pageTitle: Locator;
  readonly createButton: Locator;
  readonly createForm: Locator;
  readonly startDateInput: Locator;
  readonly endDateInput: Locator;
  readonly saveButton: Locator;
  readonly cancelButton: Locator;
  readonly periodCards: Locator;
  readonly emptyState: Locator;
  readonly errorMessage: Locator;
  readonly skeletonLoaders: Locator;

  constructor(page: Page) {
    this.page = page;
    this.pageTitle = page.getByRole('heading', { name: 'Acompanhamento Menstrual' });
    this.createButton = page.getByRole('button', { name: 'Nova menstruação' });
    this.createForm = page.locator('form').filter({ hasText: 'Nova menstruação' });
    this.startDateInput = page.getByLabel('Data de início');
    this.endDateInput = page.getByLabel('Data final (opcional)');
    this.saveButton = page.getByRole('button', { name: 'Registrar' });
    this.cancelButton = page.getByRole('button', { name: 'Cancelar' });
    this.periodCards = page.locator('[data-testid=\"period-card\"], .card').filter({ hasText: /\\d{4}-\\d{2}-\\d{2}/ });
    this.emptyState = page.getByText('Nenhum registro ainda');
    this.errorMessage = page.locator('[role=\"alert\"]').first();
    this.skeletonLoaders = page.locator('.animate-pulse');
  }

  async goto() {
    await this.page.goto('/menstrual-tracking');
    await expect(this.pageTitle).toBeVisible({ timeout: 10000 });
  }

  async gotoWithPage(page: Page) {
    await page.goto('/menstrual-tracking');
    await expect(page.getByRole('heading', { name: 'Acompanhamento Menstrual' })).toBeVisible({ timeout: 10000 });
  }

  async openCreateForm() {
    await this.createButton.click();
    await expect(this.createForm).toBeVisible();
  }

  async fillStartDate(date: string) {
    await this.startDateInput.fill(date);
  }

  async fillEndDate(date: string) {
    await this.endDateInput.fill(date);
  }

  async save() {
    await this.saveButton.click();
  }

  async cancel() {
    await this.cancelButton.click();
  }

  async createPeriod(startDate: string, endDate?: string) {
    await this.openCreateForm();
    await this.fillStartDate(startDate);
    if (endDate) {
      await this.fillEndDate(endDate);
    }
    await this.save();
  }

  async getPeriodCards() {
    return await this.periodCards.all();
  }

  async expectPeriodInList(startDate: string, endDate?: string) {
    const card = this.page.locator('.card', { hasText: startDate });
    await expect(card).toBeVisible();
    if (endDate) {
      await expect(card).toContainText(endDate);
    }
  }

  async expectEmptyState() {
    await expect(this.emptyState).toBeVisible();
  }

  async expectErrorMessage(message: string) {
    await expect(this.errorMessage).toContainText(message);
  }

  async expectLoading() {
    await expect(this.skeletonLoaders.first()).toBeVisible({ timeout: 5000 });
  }

  async expectNotLoading() {
    await expect(this.skeletonLoaders.first()).not.toBeVisible({ timeout: 10000 });
  }

  async editFirstPeriod(newStartDate: string, newEndDate?: string) {
    const editButton = this.page.locator('button:has-text(\"Editar\")').first();
    await editButton.click();
    
    const editForm = this.page.locator('form').filter({ hasText: 'Editar registro' });
    await expect(editForm).toBeVisible();
    
    await this.page.getByLabel('Data de início').fill(newStartDate);
    if (newEndDate !== undefined) {
      await this.page.getByLabel('Data final (opcional)').fill(newEndDate);
    }
    await this.page.getByRole('button', { name: 'Salvar alterações' }).click();
  }

  async deleteFirstPeriod(confirm = true) {
    const deleteButton = this.page.locator('button:has-text(\"Excluir\")').first();
    await deleteButton.click();
    
    if (confirm) {
      await this.page.on('dialog', dialog => dialog.accept());
    } else {
      await this.page.on('dialog', dialog => dialog.dismiss());
    }
  }

  async expectPeriodCount(count: number) {
    await expect(this.periodCards).toHaveCount(count);
  }
}
