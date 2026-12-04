# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: responsive.spec.ts >> Responsividade - mobileCompact >> Pagina inicial deve renderizar sem scroll horizontal
- Location: e2e\responsive.spec.ts:10:5

# Error details

```
Error: expect(received).toBeLessThanOrEqual(expected)

Expected: <= 320
Received:    594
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
        - button "Entrar" [ref=e17]
  - main [ref=e18]:
    - generic [ref=e19]:
      - generic [ref=e20]:
        - heading "Acompanhe seu ciclo com inteligência e cuidado" [level=1] [ref=e21]
        - paragraph [ref=e22]: CicloHelper é sua plataforma completa para acompanhamento menstrual, bem-estar, diário pessoal, nutrição e exercícios. Desenvolvido com privacidade e segurança como prioridade.
        - generic [ref=e23]:
          - button "Começar Grátis" [ref=e24]
          - button "Saiba Mais" [ref=e25]
      - generic [ref=e26]:
        - heading "Funcionalidades" [level=2] [ref=e27]
        - generic [ref=e28]:
          - generic [ref=e29]:
            - heading "Acompanhamento Menstrual" [level=3] [ref=e33]
            - paragraph [ref=e34]: Registre seu ciclo, fluxo, sintomas e humor. Obtenha previsões precisas baseadas no seu histórico.
          - generic [ref=e35]:
            - heading "Diário Pessoal" [level=3] [ref=e39]
            - paragraph [ref=e40]: Escreva anotações diárias, registre sentimentos e acompanhe seu bem-estar emocional ao longo do tempo.
          - generic [ref=e41]:
            - heading "Previsões Inteligentes" [level=3] [ref=e45]
            - paragraph [ref=e46]: Algoritmos que aprendem com seu padrão para prever próximas menstruações, janela fértil e TPM.
          - generic [ref=e47]:
            - heading "Nutrição" [level=3] [ref=e51]
            - paragraph [ref=e52]: Acompanhe sua alimentação, hidratação e suplementos. Receba recomendações baseadas na fase do ciclo.
          - generic [ref=e53]:
            - heading "Exercícios" [level=3] [ref=e57]
            - paragraph [ref=e58]: Planeje treinos adequados para cada fase do ciclo. Otimize performance e recuperação.
          - generic [ref=e59]:
            - heading "Privacidade Total" [level=3] [ref=e63]
            - paragraph [ref=e64]: Seus dados são criptografados, nunca compartilhados e você tem controle total. LGPD compliant.
      - generic [ref=e65]:
        - heading "Status do Sistema" [level=2] [ref=e66]
        - generic [ref=e68]:
          - heading "Health Check da API" [level=3] [ref=e70]
          - generic [ref=e72]:
            - generic [ref=e73]:
              - generic [ref=e74]: Status Geral
              - generic [ref=e75]: Saudável
            - generic [ref=e77]:
              - generic [ref=e78]: ApplicationDbContext
              - generic [ref=e81]:
                - generic [ref=e82]: OK
                - generic [ref=e83]: 2.3ms
            - paragraph [ref=e84]: "Tempo total: 2.7ms"
  - contentinfo [ref=e85]:
    - generic [ref=e86]:
      - generic [ref=e87]:
        - generic [ref=e88]:
          - generic [ref=e89]: CicloHelper
          - paragraph [ref=e94]: Acompanhamento menstrual inteligente com privacidade e segurança.
        - generic [ref=e95]:
          - heading "Produto" [level=4] [ref=e96]
          - list [ref=e97]:
            - listitem [ref=e98]:
              - link "Funcionalidades" [ref=e99] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e100]:
              - link "Preços" [ref=e101] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e102]:
              - link "Roadmap" [ref=e103] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e104]:
              - link "Changelog" [ref=e105] [cursor=pointer]:
                - /url: "#"
        - generic [ref=e106]:
          - heading "Empresa" [level=4] [ref=e107]
          - list [ref=e108]:
            - listitem [ref=e109]:
              - link "Sobre" [ref=e110] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e111]:
              - link "Blog" [ref=e112] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e113]:
              - link "Carreiras" [ref=e114] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e115]:
              - link "Contato" [ref=e116] [cursor=pointer]:
                - /url: "#"
        - generic [ref=e117]:
          - heading "Legal" [level=4] [ref=e118]
          - list [ref=e119]:
            - listitem [ref=e120]:
              - link "Privacidade" [ref=e121] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e122]:
              - link "Termos de Uso" [ref=e123] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e124]:
              - link "Cookies" [ref=e125] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=e126]:
              - link "LGPD" [ref=e127] [cursor=pointer]:
                - /url: "#"
      - paragraph [ref=e129]: © 2026 CicloHelper. Todos os direitos reservados.
```

# Test source

```ts
  1  | import { test, expect } from './fixtures/test-fixtures';
  2  | import { VIEWPORTS, type ViewportName } from './utils/helpers';
  3  | 
  4  | const viewports: ViewportName[] = ['desktop', 'tablet', 'mobile', 'mobileCompact'];
  5  | 
  6  | for (const viewportName of viewports) {
  7  |   test.describe('Responsividade - ' + viewportName, () => {
  8  |     test.use({ viewport: VIEWPORTS[viewportName] });
  9  | 
  10 |     test('Pagina inicial deve renderizar sem scroll horizontal', async ({ page }) => {
  11 |       await page.goto('/');
  12 |       const bodyWidth = await page.evaluate(() => document.body.scrollWidth);
  13 |       const viewportWidth = VIEWPORTS[viewportName].width;
> 14 |       expect(bodyWidth).toBeLessThanOrEqual(viewportWidth);
     |                         ^ Error: expect(received).toBeLessThanOrEqual(expected)
  15 |     });
  16 | 
  17 |     test('Modal de login deve ser acessivel', async ({ page, loginPage }) => {
  18 |       await page.goto('/');
  19 |       await page.getByRole('button', { name: 'Entrar' }).click();
  20 |       await loginPage.expectOnEmailStep();
  21 |       const modal = loginPage.modal;
  22 |       const box = await modal.boundingBox();
  23 |       expect(box).not.toBeNull();
  24 |       if (box) {
  25 |         expect(box.width).toBeLessThanOrEqual(VIEWPORTS[viewportName].width);
  26 |       }
  27 |     });
  28 | 
  29 |     test('Formulario de e-mail deve ser usavel', async ({ page, loginPage }) => {
  30 |       await loginPage.goto();
  31 |       await loginPage.fillEmail('test@example.com');
  32 |       await expect(loginPage.emailInput).toHaveValue('test@example.com');
  33 |     });
  34 | 
  35 |     test('Navegacao do header deve funcionar', async ({ page }) => {
  36 |       await page.goto('/');
  37 |       const header = page.locator('header');
  38 |       await expect(header).toBeVisible();
  39 |     });
  40 |   });
  41 | }
  42 | 
  43 | test.describe('Responsividade - Tela de Acompanhamento Menstrual (requer auth)', () => {
  44 |   // These tests require authentication - skip for now
  45 |   for (const viewportName of viewports) {
  46 |     test.skip(viewportName + ' - Tela menstrual deve carregar', async ({ page, menstrualTrackingPage }) => {
  47 |       test.use({ viewport: VIEWPORTS[viewportName] });
  48 |       await menstrualTrackingPage.goto();
  49 |       await expect(menstrualTrackingPage.pageTitle).toBeVisible();
  50 |     });
  51 |   }
  52 | });
  53 | 
```