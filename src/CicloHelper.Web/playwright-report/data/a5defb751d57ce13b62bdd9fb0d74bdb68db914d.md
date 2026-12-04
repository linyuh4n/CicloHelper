# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: auth.spec.ts >> Autenticação - Login por e-mail >> Acessibilidade e navegação por teclado >> Deve navegar por Tab entre campos
- Location: e2e\auth.spec.ts:90:5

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
                - generic [ref=f1e83]: 1.9ms
            - paragraph [ref=f1e84]: "Tempo total: 2.2ms"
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