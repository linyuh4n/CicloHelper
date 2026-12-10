import { test, expect } from "./fixtures/test-fixtures";
import { VIEWPORTS, type ViewportName } from "./utils/helpers";

const viewports: ViewportName[] = ["desktop", "tablet", "mobile", "mobileCompact"];

for (const viewportName of viewports) {
  test.describe("Responsividade - " + viewportName, () => {
    test.use({ viewport: VIEWPORTS[viewportName] });

    test("Pagina inicial deve renderizar sem scroll horizontal", async ({ page }) => {
      await page.goto("/");
      // Find which element is causing the overflow
      const overflowElements = await page.evaluate(() => {
        const results: Array<{ tag: string; class: string; width: number; scrollWidth: number }> = [];
        const checkElement = (el: HTMLElement) => {
          const rect = el.getBoundingClientRect();
          if (el.scrollWidth > window.innerWidth && el.scrollWidth > 300) {
            results.push({
              tag: el.tagName.toLowerCase(),
              class: el.className,
              width: rect.width,
              scrollWidth: el.scrollWidth,
            });
          }
        };
        document.querySelectorAll("*").forEach(el => checkElement(el as HTMLElement));
        return results;
      });
      console.log("Overflow elements:", JSON.stringify(overflowElements, null, 2));
      
      // Check for visual horizontal overflow
      const hasHorizontalOverflow = await page.evaluate(() => {
        return document.documentElement.scrollWidth > document.documentElement.clientWidth;
      });
      expect(hasHorizontalOverflow).toBe(false);
    });

    test("Modal de login deve ser acessivel", async ({ page, loginPage }) => {
      await page.goto("/");
      await page.getByRole("button", { name: "Entrar" }).click();
      await loginPage.expectOnEmailStep();
      const modal = loginPage.modal;
      const box = await modal.boundingBox();
      expect(box).not.toBeNull();
      if (box) {
        expect(box.width).toBeLessThanOrEqual(VIEWPORTS[viewportName].width);
      }
    });

    test("Formulario de e-mail deve ser usavel", async ({ page, loginPage }) => {
      await loginPage.goto();
      await loginPage.fillEmail("test@example.com");
      await expect(loginPage.emailInput).toHaveValue("test@example.com");
    });

    test("Navegacao do header deve funcionar", async ({ page }) => {
      await page.goto("/");
      const header = page.locator("header");
      await expect(header).toBeVisible();
    });
  });
}

test.describe("Responsividade - Tela de Acompanhamento Menstrual (requer auth)", () => {
  for (const viewportName of viewports) {
    test.skip(viewportName + " - Tela menstrual deve carregar", async ({ page, menstrualTrackingPage }) => {
      test.use({ viewport: VIEWPORTS[viewportName] });
      await menstrualTrackingPage.goto();
      await expect(menstrualTrackingPage.pageTitle).toBeVisible();
    });
  }
});
