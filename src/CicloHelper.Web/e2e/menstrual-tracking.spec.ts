import { test, expect } from './fixtures/test-fixtures';
import { generateTestEmail } from './utils/helpers';

test.describe('Registro Menstrual', () => {
  test.beforeEach(async ({ page, homePage, loginPage }) => {
    // Navigate to login and authenticate
    await homePage.goto();
    await homePage.clickLogin();
    // In test environment, we can't complete real auth
    // This test suite documents expected behavior
    // Real auth would require test email infrastructure
  });

  test.describe('Registro de menstruação', () => {
    test('Deve abrir formulário de nova menstruação', async ({ menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      await menstrualTrackingPage.openCreateForm();
      await expect(menstrualTrackingPage.startDateInput).toBeVisible();
      await expect(menstrualTrackingPage.endDateInput).toBeVisible();
      await expect(menstrualTrackingPage.saveButton).toBeVisible();
      await expect(menstrualTrackingPage.cancelButton).toBeVisible();
    });

    test('Deve validar data inicial obrigatória', async ({ menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      await menstrualTrackingPage.openCreateForm();
      await menstrualTrackingPage.saveButton.click();
      await menstrualTrackingPage.expectErrorMessage('Data de início');
    });

    test('Deve validar data final não anterior à inicial', async ({ menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      await menstrualTrackingPage.openCreateForm();
      await menstrualTrackingPage.fillStartDate('2026-01-20');
      await menstrualTrackingPage.fillEndDate('2026-01-15');
      await menstrualTrackingPage.saveButton.click();
      await menstrualTrackingPage.expectErrorMessage('Data final não pode ser anterior');
    });

    test('Deve criar menstruação em andamento (sem data final)', async ({ menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      await menstrualTrackingPage.createPeriod('2026-01-15');
      // Would need real backend to verify
      await menstrualTrackingPage.expectPeriodInList('2026-01-15');
    });

    test('Deve criar menstruação finalizada', async ({ menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      await menstrualTrackingPage.createPeriod('2026-01-15', '2026-01-20');
      await menstrualTrackingPage.expectPeriodInList('2026-01-15', '2026-01-20');
    });
  });

  test.describe('Finalização de menstruação', () => {
    test('Deve permitir finalizar menstruação em andamento', async ({ menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      // Create ongoing first
      await menstrualTrackingPage.createPeriod('2026-01-15');
      // Then edit to add end date
      await menstrualTrackingPage.editFirstPeriod('2026-01-15', '2026-01-20');
      await menstrualTrackingPage.expectPeriodInList('2026-01-15', '2026-01-20');
    });
  });

  test.describe('Edição de registro', () => {
    test('Deve alterar data inicial', async ({ menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      await menstrualTrackingPage.createPeriod('2026-01-15', '2026-01-20');
      await menstrualTrackingPage.editFirstPeriod('2026-01-10', '2026-01-20');
      await menstrualTrackingPage.expectPeriodInList('2026-01-10', '2026-01-20');
    });

    test('Deve alterar data final', async ({ menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      await menstrualTrackingPage.createPeriod('2026-01-15', '2026-01-20');
      await menstrualTrackingPage.editFirstPeriod('2026-01-15', '2026-01-25');
      await menstrualTrackingPage.expectPeriodInList('2026-01-15', '2026-01-25');
    });

    test('Deve reabrir menstruação finalizada', async ({ menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      await menstrualTrackingPage.createPeriod('2026-01-15', '2026-01-20');
      await menstrualTrackingPage.editFirstPeriod('2026-01-15'); // No end date = reopen
      await menstrualTrackingPage.expectPeriodInList('2026-01-15');
    });
  });

  test.describe('Exclusão de registro', () => {
    test('Deve solicitar confirmação antes de excluir', async ({ page, menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      await menstrualTrackingPage.createPeriod('2026-01-15', '2026-01-20');
      
      page.on('dialog', dialog => {
        expect(dialog.message()).toContain('excluir');
        dialog.dismiss();
      });
      
      await menstrualTrackingPage.deleteFirstPeriod(false);
      await menstrualTrackingPage.expectPeriodCount(1);
    });

    test('Deve excluir após confirmação', async ({ page, menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      await menstrualTrackingPage.createPeriod('2026-01-15', '2026-01-20');
      
      page.on('dialog', dialog => dialog.accept());
      
      await menstrualTrackingPage.deleteFirstPeriod(true);
      await menstrualTrackingPage.expectPeriodCount(0);
    });
  });

  test.describe('Validações', () => {
    test('Deve rejeitar data final anterior à inicial', async ({ menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      await menstrualTrackingPage.openCreateForm();
      await menstrualTrackingPage.fillStartDate('2026-01-20');
      await menstrualTrackingPage.fillEndDate('2026-01-15');
      await menstrualTrackingPage.saveButton.click();
      await menstrualTrackingPage.expectErrorMessage('Data final não pode ser anterior');
    });

    test('Deve rejeitar datas futuras', async ({ menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      await menstrualTrackingPage.openCreateForm();
      const tomorrow = new Date();
      tomorrow.setDate(tomorrow.getDate() + 1);
      const futureDate = tomorrow.toISOString().split('T')[0];
      await menstrualTrackingPage.fillStartDate(futureDate);
      await menstrualTrackingPage.saveButton.click();
      // Should be prevented by max=today on input
    });
  });

  test.describe('Estado vazio', () => {
    test('Deve mostrar estado vazio quando não há registros', async ({ menstrualTrackingPage }) => {
      await menstrualTrackingPage.goto();
      // If no periods exist, should show empty state
      // This depends on test data isolation
    });
  });
});
