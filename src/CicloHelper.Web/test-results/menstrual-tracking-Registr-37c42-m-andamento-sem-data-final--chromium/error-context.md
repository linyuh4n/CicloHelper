# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: menstrual-tracking.spec.ts >> Registro Menstrual >> Registro de menstruação >> Deve criar menstruação em andamento (sem data final)
- Location: e2e\menstrual-tracking.spec.ts:40:5

# Error details

```
Test timeout of 30000ms exceeded.
```

```
Error: locator.click: Test timeout of 30000ms exceeded.
Call log:
  - waiting for getByRole('button', { name: 'Nova menstruação' })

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
        - heading "Acompanhe seu ciclo com inteligência e cuidado" [level=1] [ref=f1e21]
        - paragraph [ref=f1e22]: CicloHelper é sua plataforma completa para acompanhamento menstrual, bem-estar, diário pessoal, nutrição e exercícios. Desenvolvido com privacidade e segurança como prioridade.
        - generic [ref=f1e23]:
          - button "Começar Grátis" [ref=f1e24]
          - button "Saiba Mais" [ref=f1e25]
      - generic [ref=f1e26]:
        - heading "Funcionalidades" [level=2] [ref=f1e27]
        - generic [ref=f1e28]:
          - generic [ref=f1e29]:
            - heading "Acompanhamento Menstrual" [level=3] [ref=f1e33]
            - paragraph [ref=f1e34]: Registre seu ciclo, fluxo, sintomas e humor. Obtenha previsões precisas baseadas no seu histórico.
          - generic [ref=f1e35]:
            - heading "Diário Pessoal" [level=3] [ref=f1e39]
            - paragraph [ref=f1e40]: Escreva anotações diárias, registre sentimentos e acompanhe seu bem-estar emocional ao longo do tempo.
          - generic [ref=f1e41]:
            - heading "Previsões Inteligentes" [level=3] [ref=f1e45]
            - paragraph [ref=f1e46]: Algoritmos que aprendem com seu padrão para prever próximas menstruações, janela fértil e TPM.
          - generic [ref=f1e47]:
            - heading "Nutrição" [level=3] [ref=f1e51]
            - paragraph [ref=f1e52]: Acompanhe sua alimentação, hidratação e suplementos. Receba recomendações baseadas na fase do ciclo.
          - generic [ref=f1e53]:
            - heading "Exercícios" [level=3] [ref=f1e57]
            - paragraph [ref=f1e58]: Planeje treinos adequados para cada fase do ciclo. Otimize performance e recuperação.
          - generic [ref=f1e59]:
            - heading "Privacidade Total" [level=3] [ref=f1e63]
            - paragraph [ref=f1e64]: Seus dados são criptografados, nunca compartilhados e você tem controle total. LGPD compliant.
      - generic [ref=f1e65]:
        - heading "Status do Sistema" [level=2] [ref=f1e66]
        - generic [ref=f1e68]:
          - heading "Health Check da API" [level=3] [ref=f1e70]
          - generic [ref=f1e72]:
            - generic [ref=f1e73]:
              - generic [ref=f1e74]: Status Geral
              - generic [ref=f1e75]: Saudável
            - generic [ref=f1e77]:
              - generic [ref=f1e78]: ApplicationDbContext
              - generic [ref=f1e81]:
                - generic [ref=f1e82]: OK
                - generic [ref=f1e83]: 2.3ms
            - paragraph [ref=f1e84]: "Tempo total: 2.7ms"
  - contentinfo [ref=f1e85]:
    - generic [ref=f1e86]:
      - generic [ref=f1e87]:
        - generic [ref=f1e88]:
          - generic [ref=f1e89]: CicloHelper
          - paragraph [ref=f1e94]: Acompanhamento menstrual inteligente com privacidade e segurança.
        - generic [ref=f1e95]:
          - heading "Produto" [level=4] [ref=f1e96]
          - list [ref=f1e97]:
            - listitem [ref=f1e98]:
              - link "Funcionalidades" [ref=f1e99] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e100]:
              - link "Preços" [ref=f1e101] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e102]:
              - link "Roadmap" [ref=f1e103] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e104]:
              - link "Changelog" [ref=f1e105] [cursor=pointer]:
                - /url: "#"
        - generic [ref=f1e106]:
          - heading "Empresa" [level=4] [ref=f1e107]
          - list [ref=f1e108]:
            - listitem [ref=f1e109]:
              - link "Sobre" [ref=f1e110] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e111]:
              - link "Blog" [ref=f1e112] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e113]:
              - link "Carreiras" [ref=f1e114] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e115]:
              - link "Contato" [ref=f1e116] [cursor=pointer]:
                - /url: "#"
        - generic [ref=f1e117]:
          - heading "Legal" [level=4] [ref=f1e118]
          - list [ref=f1e119]:
            - listitem [ref=f1e120]:
              - link "Privacidade" [ref=f1e121] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e122]:
              - link "Termos de Uso" [ref=f1e123] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e124]:
              - link "Cookies" [ref=f1e125] [cursor=pointer]:
                - /url: "#"
            - listitem [ref=f1e126]:
              - link "LGPD" [ref=f1e127] [cursor=pointer]:
                - /url: "#"
      - paragraph [ref=f1e129]: © 2026 CicloHelper. Todos os direitos reservados.
```

# Test source

```ts
  1   | import { Page, Locator, expect } from '@playwright/test';
  2   | 
  3   | export class MenstrualTrackingPage {
  4   |   readonly page: Page;
  5   |   readonly pageTitle: Locator;
  6   |   readonly createButton: Locator;
  7   |   readonly createForm: Locator;
  8   |   readonly startDateInput: Locator;
  9   |   readonly endDateInput: Locator;
  10  |   readonly saveButton: Locator;
  11  |   readonly cancelButton: Locator;
  12  |   readonly periodCards: Locator;
  13  |   readonly emptyState: Locator;
  14  |   readonly errorMessage: Locator;
  15  |   readonly skeletonLoaders: Locator;
  16  | 
  17  |   constructor(page: Page) {
  18  |     this.page = page;
  19  |     this.pageTitle = page.getByRole('heading', { name: 'Acompanhamento Menstrual' });
  20  |     this.createButton = page.getByRole('button', { name: 'Nova menstruação' });
  21  |     this.createForm = page.locator('form').filter({ hasText: 'Nova menstruação' });
  22  |     this.startDateInput = page.getByLabel('Data de início');
  23  |     this.endDateInput = page.getByLabel('Data final (opcional)');
  24  |     this.saveButton = page.getByRole('button', { name: 'Registrar' });
  25  |     this.cancelButton = page.getByRole('button', { name: 'Cancelar' });
  26  |     this.periodCards = page.locator('[data-testid=\"period-card\"], .card').filter({ hasText: /\\d{4}-\\d{2}-\\d{2}/ });
  27  |     this.emptyState = page.getByText('Nenhum registro ainda');
  28  |     this.errorMessage = page.locator('[role=\"alert\"]').first();
  29  |     this.skeletonLoaders = page.locator('.animate-pulse');
  30  |   }
  31  | 
  32  |   async goto() {
  33  |     await this.page.goto('/menstrual-tracking');
  34  |     await expect(this.pageTitle).toBeVisible({ timeout: 10000 });
  35  |   }
  36  | 
  37  |   async openCreateForm() {
> 38  |     await this.createButton.click();
      |                             ^ Error: locator.click: Test timeout of 30000ms exceeded.
  39  |     await expect(this.createForm).toBeVisible();
  40  |   }
  41  | 
  42  |   async fillStartDate(date: string) {
  43  |     await this.startDateInput.fill(date);
  44  |   }
  45  | 
  46  |   async fillEndDate(date: string) {
  47  |     await this.endDateInput.fill(date);
  48  |   }
  49  | 
  50  |   async save() {
  51  |     await this.saveButton.click();
  52  |   }
  53  | 
  54  |   async cancel() {
  55  |     await this.cancelButton.click();
  56  |   }
  57  | 
  58  |   async createPeriod(startDate: string, endDate?: string) {
  59  |     await this.openCreateForm();
  60  |     await this.fillStartDate(startDate);
  61  |     if (endDate) {
  62  |       await this.fillEndDate(endDate);
  63  |     }
  64  |     await this.save();
  65  |   }
  66  | 
  67  |   async getPeriodCards() {
  68  |     return await this.periodCards.all();
  69  |   }
  70  | 
  71  |   async expectPeriodInList(startDate: string, endDate?: string) {
  72  |     const card = this.page.locator('.card', { hasText: startDate });
  73  |     await expect(card).toBeVisible();
  74  |     if (endDate) {
  75  |       await expect(card).toContainText(endDate);
  76  |     }
  77  |   }
  78  | 
  79  |   async expectEmptyState() {
  80  |     await expect(this.emptyState).toBeVisible();
  81  |   }
  82  | 
  83  |   async expectErrorMessage(message: string) {
  84  |     await expect(this.errorMessage).toContainText(message);
  85  |   }
  86  | 
  87  |   async expectLoading() {
  88  |     await expect(this.skeletonLoaders.first()).toBeVisible({ timeout: 5000 });
  89  |   }
  90  | 
  91  |   async expectNotLoading() {
  92  |     await expect(this.skeletonLoaders.first()).not.toBeVisible({ timeout: 10000 });
  93  |   }
  94  | 
  95  |   async editFirstPeriod(newStartDate: string, newEndDate?: string) {
  96  |     const editButton = this.page.locator('button:has-text(\"Editar\")').first();
  97  |     await editButton.click();
  98  |     
  99  |     const editForm = this.page.locator('form').filter({ hasText: 'Editar registro' });
  100 |     await expect(editForm).toBeVisible();
  101 |     
  102 |     await this.page.getByLabel('Data de início').fill(newStartDate);
  103 |     if (newEndDate !== undefined) {
  104 |       await this.page.getByLabel('Data final (opcional)').fill(newEndDate);
  105 |     }
  106 |     await this.page.getByRole('button', { name: 'Salvar alterações' }).click();
  107 |   }
  108 | 
  109 |   async deleteFirstPeriod(confirm = true) {
  110 |     const deleteButton = this.page.locator('button:has-text(\"Excluir\")').first();
  111 |     await deleteButton.click();
  112 |     
  113 |     if (confirm) {
  114 |       await this.page.on('dialog', dialog => dialog.accept());
  115 |     } else {
  116 |       await this.page.on('dialog', dialog => dialog.dismiss());
  117 |     }
  118 |   }
  119 | 
  120 |   async expectPeriodCount(count: number) {
  121 |     await expect(this.periodCards).toHaveCount(count);
  122 |   }
  123 | }
  124 | 
```