# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: responsive.spec.ts >> Responsividade - tablet >> Modal de login deve ser acessivel
- Location: e2e\responsive.spec.ts:38:5

# Error details

```
Test timeout of 30000ms exceeded.
```

```
Error: locator.click: Test timeout of 30000ms exceeded.
Call log:
  - waiting for getByRole('button', { name: 'Entrar' })

```

# Page snapshot

```yaml
- generic [ref=e3]:
  - banner [ref=e4]:
    - generic [ref=e6]:
      - generic [ref=e7]: CicloHelper
      - navigation [ref=e12]:
        - link "Funcionalidades" [ref=e13] [cursor=pointer]:
          - /url: "#"
        - link "Preços" [ref=e14] [cursor=pointer]:
          - /url: "#"
        - link "Roadmap" [ref=e15] [cursor=pointer]:
          - /url: "#"
        - link "Changelog" [ref=e16] [cursor=pointer]:
          - /url: "#"
  - main [ref=e18]
  - contentinfo [ref=e21]:
    - generic [ref=e22]:
      - generic [ref=e23]:
        - generic [ref=e24]:
          - generic [ref=e25]: CicloHelper
          - paragraph [ref=e30]: Acompanhamento menstrual inteligente com privacidade e segurança.
        - generic [ref=e31]:
          - heading "Produto" [level=4] [ref=e32]
          - list [ref=e33]:
            - listitem [ref=e34]:
              - link "Funcionalidades" [ref=e35] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e36]:
              - link "Preços" [ref=e37] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e38]:
              - link "Roadmap" [ref=e39] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e40]:
              - link "Changelog" [ref=e41] [cursor=pointer]:
                - /url: "#"
        - generic [ref=e42]:
          - heading "Empresa" [level=4] [ref=e43]
          - list [ref=e44]:
            - listitem [ref=e45]:
              - link "Sobre" [ref=e46] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e47]:
              - link "Blog" [ref=e48] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e49]:
              - link "Carreiras" [ref=e50] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e51]:
              - link "Contato" [ref=e52] [cursor=pointer]:
                - /url: "#"
        - generic [ref=e53]:
          - heading "Legal" [level=4] [ref=e54]
          - list [ref=e55]:
            - listitem [ref=e56]:
              - link "Privacidade" [ref=e57] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e58]:
              - link "Termos de Uso" [ref=e59] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e60]:
              - link "Cookies" [ref=e61] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e62]:
              - link "LGPD" [ref=e63] [cursor=pointer]:
                - /url: "#"
      - paragraph [ref=e65]: © 2026 CicloHelper. Todos os direitos reservados.
```

# Test source

```ts
  1  | import { test, expect } from "./fixtures/test-fixtures";
  2  | import { VIEWPORTS, type ViewportName } from "./utils/helpers";
  3  | 
  4  | const viewports: ViewportName[] = ["desktop", "tablet", "mobile", "mobileCompact"];
  5  | 
  6  | for (const viewportName of viewports) {
  7  |   test.describe("Responsividade - " + viewportName, () => {
  8  |     test.use({ viewport: VIEWPORTS[viewportName] });
  9  | 
  10 |     test("Pagina inicial deve renderizar sem scroll horizontal", async ({ page }) => {
  11 |       await page.goto("/");
  12 |       // Find which element is causing the overflow
  13 |       const overflowElements = await page.evaluate(() => {
  14 |         const results: Array<{ tag: string; class: string; width: number; scrollWidth: number }> = [];
  15 |         const checkElement = (el: HTMLElement) => {
  16 |           const rect = el.getBoundingClientRect();
  17 |           if (el.scrollWidth > window.innerWidth && el.scrollWidth > 300) {
  18 |             results.push({
  19 |               tag: el.tagName.toLowerCase(),
  20 |               class: el.className,
  21 |               width: rect.width,
  22 |               scrollWidth: el.scrollWidth,
  23 |             });
  24 |           }
  25 |         };
  26 |         document.querySelectorAll("*").forEach(el => checkElement(el as HTMLElement));
  27 |         return results;
  28 |       });
  29 |       console.log("Overflow elements:", JSON.stringify(overflowElements, null, 2));
  30 |       
  31 |       // Check for visual horizontal overflow
  32 |       const hasHorizontalOverflow = await page.evaluate(() => {
  33 |         return document.documentElement.scrollWidth > document.documentElement.clientWidth;
  34 |       });
  35 |       expect(hasHorizontalOverflow).toBe(false);
  36 |     });
  37 | 
  38 |     test("Modal de login deve ser acessivel", async ({ page, loginPage }) => {
  39 |       await page.goto("/");
> 40 |       await page.getByRole("button", { name: "Entrar" }).click();
     |                                                          ^ Error: locator.click: Test timeout of 30000ms exceeded.
  41 |       await loginPage.expectOnEmailStep();
  42 |       const modal = loginPage.modal;
  43 |       const box = await modal.boundingBox();
  44 |       expect(box).not.toBeNull();
  45 |       if (box) {
  46 |         expect(box.width).toBeLessThanOrEqual(VIEWPORTS[viewportName].width);
  47 |       }
  48 |     });
  49 | 
  50 |     test("Formulario de e-mail deve ser usavel", async ({ page, loginPage }) => {
  51 |       await loginPage.goto();
  52 |       await loginPage.fillEmail("test@example.com");
  53 |       await expect(loginPage.emailInput).toHaveValue("test@example.com");
  54 |     });
  55 | 
  56 |     test("Navegacao do header deve funcionar", async ({ page }) => {
  57 |       await page.goto("/");
  58 |       const header = page.locator("header");
  59 |       await expect(header).toBeVisible();
  60 |     });
  61 |   });
  62 | }
  63 | 
  64 | test.describe("Responsividade - Tela de Acompanhamento Menstrual (requer auth)", () => {
  65 |   for (const viewportName of viewports) {
  66 |     test.skip(viewportName + " - Tela menstrual deve carregar", async ({ page, menstrualTrackingPage }) => {
  67 |       test.use({ viewport: VIEWPORTS[viewportName] });
  68 |       await menstrualTrackingPage.goto();
  69 |       await expect(menstrualTrackingPage.pageTitle).toBeVisible();
  70 |     });
  71 |   }
  72 | });
  73 | 
```