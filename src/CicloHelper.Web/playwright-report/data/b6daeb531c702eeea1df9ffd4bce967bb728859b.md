# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: auth.spec.ts >> Autenticação - Login por e-mail >> Fluxo com código válido (simulado) >> Deve auto-submit ao colar 6 dígitos
- Location: e2e\auth.spec.ts:71:5

# Error details

```
Test timeout of 30000ms exceeded.
```

```
Error: locator.click: Test timeout of 30000ms exceeded.
Call log:
  - waiting for getByRole('button', { name: 'Enviar cÃ³digo' })

```

# Page snapshot

```yaml
- generic [ref=f1e3]:
  - banner [ref=f1e4]:
    - generic [ref=f1e6]:
      - generic [ref=f1e7]: CicloHelper
      - navigation [ref=f1e12]:
        - link "Funcionalidades" [ref=f1e13] [cursor=pointer]:
          - /url: "#"
        - link "Preços" [ref=f1e14] [cursor=pointer]:
          - /url: "#"
        - link "Roadmap" [ref=f1e15] [cursor=pointer]:
          - /url: "#"
        - link "Changelog" [ref=f1e16] [cursor=pointer]:
          - /url: "#"
        - button "Entrar" [ref=f1e17]
  - main [ref=f1e18]:
    - generic [ref=f1e19]:
      - generic [ref=f1e20]:
        - button "Fechar" [ref=f1e21]
        - heading "Entrar no CicloHelper" [level=1] [ref=f1e27]
        - paragraph [ref=f1e28]: Informe seu e-mail para receber um código de acesso
      - generic [ref=f1e30]:
        - generic [ref=f1e31]:
          - generic [ref=f1e32]: Endereço de e-mail
          - textbox "Endereço de e-mail" [active] [ref=f1e36]:
            - /placeholder: seu@email.com
            - text: test-1796329209768-on9a2c@ciclohelper.test
        - button "Enviar código" [ref=f1e37]
        - paragraph [ref=f1e38]: O código será enviado para seu e-mail e expira em 10 minutos. Nunca compartilhe este código com ninguém.
      - paragraph [ref=f1e39]:
        - text: Ao continuar, você concorda com nossos
        - link "Termos de Uso" [ref=f1e40] [cursor=pointer]:
          - /url: "#"
        - text: e
        - link "Política de Privacidade" [ref=f1e41] [cursor=pointer]:
          - /url: "#"
        - text: .
  - contentinfo [ref=f1e42]:
    - generic [ref=f1e43]:
      - generic [ref=f1e44]:
        - generic [ref=f1e45]:
          - generic [ref=f1e46]: CicloHelper
          - paragraph [ref=f1e51]: Acompanhamento menstrual inteligente com privacidade e segurança.
        - generic [ref=f1e52]:
          - heading "Produto" [level=4] [ref=f1e53]
          - list [ref=f1e54]:
            - listitem [ref=f1e55]:
              - link "Funcionalidades" [ref=f1e56] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e57]:
              - link "Preços" [ref=f1e58] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e59]:
              - link "Roadmap" [ref=f1e60] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e61]:
              - link "Changelog" [ref=f1e62] [cursor=pointer]:
                - /url: "#"
        - generic [ref=f1e63]:
          - heading "Empresa" [level=4] [ref=f1e64]
          - list [ref=f1e65]:
            - listitem [ref=f1e66]:
              - link "Sobre" [ref=f1e67] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e68]:
              - link "Blog" [ref=f1e69] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e70]:
              - link "Carreiras" [ref=f1e71] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e72]:
              - link "Contato" [ref=f1e73] [cursor=pointer]:
                - /url: "#"
        - generic [ref=f1e74]:
          - heading "Legal" [level=4] [ref=f1e75]
          - list [ref=f1e76]:
            - listitem [ref=f1e77]:
              - link "Privacidade" [ref=f1e78] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e79]:
              - link "Termos de Uso" [ref=f1e80] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e81]:
              - link "Cookies" [ref=f1e82] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e83]:
              - link "LGPD" [ref=f1e84] [cursor=pointer]:
                - /url: "#"
      - paragraph [ref=f1e86]: © 2026 CicloHelper. Todos os direitos reservados.
```

# Test source

```ts
  1   | import { Page, Locator, expect } from '@playwright/test';
  2   | 
  3   | export class LoginPage {
  4   |   readonly page: Page;
  5   |   readonly emailInput: Locator;
  6   |   readonly sendCodeButton: Locator;
  7   |   readonly codeInputs: Locator[];
  8   |   readonly verifyButton: Locator;
  9   |   readonly backToEmailLink: Locator;
  10  |   readonly resendCodeButton: Locator;
  11  |   readonly errorMessage: Locator;
  12  |   readonly loadingSpinner: Locator;
  13  |   readonly modal: Locator;
  14  |   readonly closeButton: Locator;
  15  | 
  16  |   constructor(page: Page) {
  17  |     this.page = page;
  18  |     this.emailInput = page.getByLabel('E-mail');
  19  |     this.sendCodeButton = page.getByRole('button', { name: 'Enviar cÃ³digo' });
  20  |     this.codeInputs = [
  21  |       page.locator('input[inputmode=\"numeric\"]').nth(0),
  22  |       page.locator('input[inputmode=\"numeric\"]').nth(1),
  23  |       page.locator('input[inputmode=\"numeric\"]').nth(2),
  24  |       page.locator('input[inputmode=\"numeric\"]').nth(3),
  25  |       page.locator('input[inputmode=\"numeric\"]').nth(4),
  26  |       page.locator('input[inputmode=\"numeric\"]').nth(5),
  27  |     ];
  28  |     this.verifyButton = page.getByRole('button', { name: 'Confirmar cÃ³digo' });
  29  |     this.backToEmailLink = page.getByRole('button', { name: 'Alterar e-mail' });
  30  |     this.resendCodeButton = page.getByRole('button', { name: 'Reenviar cÃ³digo' });
  31  |     this.errorMessage = page.locator('[role=\"alert\"]').first();
  32  |     this.loadingSpinner = page.locator('.animate-spin');
  33  |     this.modal = page.locator('.max-w-md.w-full');
  34  |     this.closeButton = page.getByRole('button', { name: 'Fechar' });
  35  |   }
  36  | 
  37  |   async goto() {
  38  |     await this.page.goto('/');
  39  |     await this.page.getByRole('button', { name: 'Entrar' }).click();
  40  |     await expect(this.modal).toBeVisible();
  41  |   }
  42  | 
  43  |   async fillEmail(email: string) {
  44  |     await this.emailInput.fill(email);
  45  |   }
  46  | 
  47  |   async clickSendCode() {
> 48  |     await this.sendCodeButton.click();
      |                               ^ Error: locator.click: Test timeout of 30000ms exceeded.
  49  |   }
  50  | 
  51  |   async requestCode(email: string) {
  52  |     await this.fillEmail(email);
  53  |     await this.clickSendCode();
  54  |   }
  55  | 
  56  |   async fillCode(code: string) {
  57  |     for (let i = 0; i < code.length && i < 6; i++) {
  58  |       await this.codeInputs[i].fill(code[i]);
  59  |     }
  60  |   }
  61  | 
  62  |   async clickVerify() {
  63  |     await this.verifyButton.click();
  64  |   }
  65  | 
  66  |   async clickBackToEmail() {
  67  |     await this.backToEmailLink.click();
  68  |   }
  69  | 
  70  |   async clickResendCode() {
  71  |     await this.resendCodeButton.click();
  72  |   }
  73  | 
  74  |   async closeModal() {
  75  |     await this.closeButton.click();
  76  |   }
  77  | 
  78  |   async expectErrorMessage(message: string) {
  79  |     await expect(this.errorMessage).toContainText(message);
  80  |   }
  81  | 
  82  |   async expectNoError() {
  83  |     await expect(this.errorMessage).not.toBeVisible();
  84  |   }
  85  | 
  86  |   async expectLoading() {
  87  |     await expect(this.loadingSpinner).toBeVisible();
  88  |   }
  89  | 
  90  |   async expectNotLoading() {
  91  |     await expect(this.loadingSpinner).not.toBeVisible();
  92  |   }
  93  | 
  94  |   async expectOnCodeStep() {
  95  |     await expect(this.page.getByRole('heading', { name: 'Verificar seu e-mail' })).toBeVisible();
  96  |   }
  97  | 
  98  |   async expectOnEmailStep() {
  99  |     await expect(this.page.getByRole('heading', { name: 'Entrar no CicloHelper' })).toBeVisible();
  100 |   }
  101 | 
  102 |   async expectResendCooldown(seconds: number) {
  103 |     await expect(this.page.getByText(new RegExp('Reenviar cÃ³digo em.*' + seconds + 's'))).toBeVisible();
  104 |   }
  105 | 
  106 |   async expectCanResend() {
  107 |     await expect(this.resendCodeButton).toBeVisible();
  108 |   }
  109 | }
  110 | 
```