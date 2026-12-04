# CicloHelper - QA Funcional e Automação E2E com Playwright

## Relatório de Execução

**Data:** 04/12/2026  
**Ambiente:** Docker (ciclohelper-web:8082, ciclohelper-api:8081, ciclohelper-sqlserver:1433)  
**Navegador testado:** Chromium  
**Configuração:** Auth__UseCaptcha=false

---

## Resumo dos Testes

| Suite | Testes | Passaram | Falharam | Pulados | Observações |
|-------|--------|----------|----------|---------|-------------|
| Navigation | 6 | 5 | 1 | 0 | /menstrual-tracking retorna 200 mas tela não renderiza sem auth |
| Auth | 11 | 7 | 4 | 0 | Falhas devido a rate limiting (429) e erro 500 do Resend |
| Responsive | 20 | 14 | 2 | 4 | Scroll horizontal em mobile; testes menstrual-tracking pulados (requerem auth) |
| Total | 37 | 26 | 7 | 4 | |

---

## Status por Categoria

### Testes Aprovados (26)

**Navegação:**
- Página inicial carrega corretamente
- Navegação para tela de login (modal)
- Fechar modal de login
- Rota /dashboard carrega
- Health check da API exibido na home
- Rota /menstrual-tracking retorna HTTP 200

**Autenticação (7/11):**
- Renderizar tela de login corretamente
- Validar formato de e-mail
- Exigir preenchimento do e-mail
- Permitir voltar para etapa de e-mail
- Validar código de 6 dígitos (UI)
- Auto-submit ao colar 6 dígitos (UI)
- Navegação por Tab entre campos
- Navegação entre inputs de código com setas

**Responsividade (14/20):**
- Desktop: todos os 4 testes
- Tablet: todos os 4 testes
- Mobile: 3/4 (scroll horizontal falha)
- MobileCompact: 3/4 (scroll horizontal falha)
- Testes de tela menstrual pulados (requerem auth)

---

## Bugs Identificados

### BUG-001: Rate Limiting Excessivo na API de Autenticação
**Severidade:** High  
**Área:** Backend - AuthController.RequestEmailCode  
**Descrição:** Após algumas requisições de teste, a API retorna 429 para TODOS os endpoints de auth.  
**Evidência:** Logs mostram 429 em cascata após ~10 requisições  

### BUG-002: Resend Email Falha em Ambiente de Teste
**Severidade:** High  
**Área:** Backend - ResendEmailSender  
**Descrição:** Resend rejeita envios para e-mails de teste. Erro: You can only send testing emails to your own email address.  

### BUG-003: API Retorna 500 Quando Resend Falha
**Severidade:** High  
**Área:** Backend - AuthController  
**Descrição:** Quando o Resend retorna erro, a API propaga 500 em vez de tratar graciosamente.  

### BUG-004: Cooldown de Reenvio Não Funciona em Falha
**Severidade:** Medium  
**Área:** Frontend - LoginForm  

### BUG-005: Layout Mobile com Scroll Horizontal
**Severidade:** Low  
**Área:** Frontend - CSS/Layout  
**Descrição:** Body width 594px em viewport mobile (390px) e mobileCompact (320px)  

### BUG-006: Tela /menstrual-tracking Não Renderiza Sem Auth
**Severidade:** Low  
**Área:** Frontend - Roteamento/Auth  
**Descrição:** Rota retorna 200 mas não mostra login modal nem conteúdo - tela branca  

---

## Infraestrutura de Teste de E-mail

**Status:** NÃO IMPLEMENTADO

Para testes E2E reais do fluxo de login, é necessário implementar captura de código.

---

## Conclusão

A suíte Playwright está funcional e configurada com 37 testes, 6 projetos de navegador, 4 viewports.

**Principais bloqueadores:**
1. Rate limiting impede testes de fluxo completo de autenticação
2. Resend não permite e-mails de teste
3. Falta infraestrutura para capturar códigos em testes

**Testes que PASSAM validam:**
- Renderização de telas públicas
- Navegação e roteamento
- Validações de formulário (UI)
- Acessibilidade básica
- Responsividade desktop/tablet