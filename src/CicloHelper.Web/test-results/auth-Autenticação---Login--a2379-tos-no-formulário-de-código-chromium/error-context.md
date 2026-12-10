# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: auth.spec.ts >> Autenticação - Login por e-mail >> Fluxo com código válido (simulado) >> Deve aceitar 6 dígitos no formulário de código
- Location: e2e\auth.spec.ts:73:5

# Error details

```
Test timeout of 30000ms exceeded.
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
            - text: test-1796918150424-hf32wc@ciclohelper.test
        - button "Enviar código" [disabled] [ref=f1e37]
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