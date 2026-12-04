# CicloHelper — Instruções permanentes para Codex

## 1. Contexto do produto

CicloHelper é uma aplicação web de acompanhamento menstrual e bem-estar. Trata dados pessoais e dados sensíveis, incluindo informações menstruais, sintomas, fertilidade, gravidez e diário pessoal.

A aplicação deve seguir privacy by design, security by design, minimização de dados e LGPD. Não fazer afirmações médicas, diagnósticos ou prescrições.

## 2. Arquitetura aprovada

- Backend: C# / .NET 10 / ASP.NET Core Web API.
- Frontend: React + TypeScript + Vite.
- Banco: SQL Server.
- Arquitetura: Clean Architecture + Modular Monolith.
- API: REST JSON versionada em `/api/v1`.
- Contratos: DTOs separados das entidades de domínio.
- Erros: Problem Details RFC 9457.
- Datas de calendário: `DateOnly`; instantes: UTC/`DateTimeOffset`.
- Persistência: EF Core Code First; Dapper somente com justificativa concreta.
- Testes: unitários e integração; E2E quando aplicável.
- Não introduzir microserviços, filas externas ou infraestrutura nova sem ADR e aprovação.

## 3. Decisões de autenticação já estabelecidas

- Usuários comuns autenticam por código de uso único enviado ao e-mail via Resend.
- O código é gerado e validado exclusivamente no backend.
- ALTCHA deve ser validado no backend antes de permitir solicitação de código.
- O frontend não recebe tokens de provedores nem segredos.
- Sessão gerenciada pelo backend/BFF com cookies seguros.
- SSO Google/Apple está adiado; não reintroduzir sem solicitação explícita.
- A autenticação administrativa e seu MFA não devem ser enfraquecidos.
- Preservar CSRF/antiforgery, validação de origem, rate limiting, auditoria e revogação de sessão.

## 4. Segurança e dados sensíveis

- Nunca registrar códigos de autenticação, tokens, cookies, API keys, DEKs, KEKs ou conteúdo sensível.
- Nunca persistir dados sensíveis em plaintext quando a arquitetura exigir criptografia de aplicação.
- Não confiar em `UserId`, role ou permissões enviados pelo frontend.
- Toda operação com dados do usuário deve validar identidade, autorização e propriedade no backend.
- Não permitir acesso administrativo a dados menstruais/diário individual.
- Segredos nunca devem ser adicionados ao Git, testes, exemplos reais ou documentação.
- Em produção, falhas de Key Vault ou de mecanismos criptográficos devem falhar de forma segura; não criar fallback inseguro.
- Não alterar algoritmos, formatos criptográficos, política de chaves ou fluxo de exclusão sem revisão especializada e aprovação humana.

## 5. Regras de execução

1. Inspecione o código e a documentação antes de editar.
2. Identifique o comportamento atual e os componentes reutilizáveis.
3. Apresente plano curto e riscos antes de mudanças abrangentes.
4. Faça alterações incrementais e focadas.
5. Não recrie a solução nem remova funcionalidades existentes para simplificar.
6. Não sobrescreva decisões aprovadas sem apontar conflito e obter aprovação.
7. Não invente endpoints, tabelas, propriedades, comandos ou versões: confirme no repositório.
8. Não adicione dependências sem verificar manutenção, compatibilidade, licença e necessidade.
9. Não faça refatoração ampla fora do escopo.
10. Não execute comandos destrutivos nem altere produção sem autorização explícita.
11. Não faça commit, push, merge, release ou deploy sem pedido explícito.
12. Não marque uma tarefa como concluída sem executar os testes relevantes ou explicar exatamente por que não foi possível.

## 6. Padrões de implementação

- Seguir convenções e abstrações já existentes.
- Manter controllers/endpoints finos.
- Regras de negócio não devem ficar em controllers ou componentes React.
- Validar entrada no backend mesmo que exista validação frontend.
- Usar consultas parametrizadas.
- Tratar concorrência e idempotência em operações críticas.
- Preferir mudanças compatíveis e migrations incrementais.
- Evitar generic repository sem justificativa.
- Evitar abstrações especulativas e overengineering.
- Não duplicar serviços, DTOs ou componentes existentes.
- Frontend: acessibilidade, estados loading/empty/error, responsividade e formulários validados.
- Não persistir dados sensíveis no `localStorage` ou `sessionStorage`.

## 7. Testes e qualidade

- Adicionar testes para comportamento novo e regressões relevantes.
- Testar autorização negativa, isolamento multiusuário e falhas.
- Não depender de serviços externos reais em testes comuns.
- Não enfraquecer, remover ou tornar testes permissivos para obter build verde.
- Investigar testes falhando antes de atualizar snapshots ou expectativas.
- Executar build, lint, testes e migrations checks disponíveis no repositório.

## 8. Uso dos agentes

Consulte `docs/agents/ORCHESTRATION.md` e `docs/agents/WORKFLOWS.md`.

Delegue tarefas independentes somente quando contratos e fronteiras estiverem claros. Não permita que agentes diferentes editem simultaneamente os mesmos arquivos. O agente principal coordena, integra e resolve conflitos.

O Code Reviewer deve revisar de forma independente e não editar arquivos durante a revisão. A revisão deve ser feita em sandbox/checkout read-only quando for necessária garantia técnica.

## 9. Relatório obrigatório

Ao concluir uma tarefa, informe:
- Resumo da alteração.
- Arquivos criados/modificados.
- Decisões e premissas.
- Testes e comandos executados, com resultados.
- Migrations e impacto de dados.
- Riscos, limitações e pendências.
- Aprovações humanas ainda necessárias.


## Edição de arquivos (obrigatório)

Ambiente: Windows + PowerShell 7. Python NÃO está instalado.

### Regra principal
- Não escreva ou edite arquivos de código via shell (`Set-Content`, `Add-Content`,
  `AppendAllText`, here-strings, `echo >`, `cmd`, `pwsh -Command`, `powershell -Command` aninhado).
  Aspas, `$`, `@` e `^` do C# são corrompidos pelo escaping. Arquivos gerados por CLIs oficiais (dotnet ef, dotnet new, npm) e git mv são permitidos.
- SEMPRE use a ferramenta `apply_patch` para criar, editar ou apagar arquivos.
- Use o shell somente para ler, buscar, compilar, testar e rodar git.

### Formato do apply_patch (caminhos relativos à raiz do repo)

Editar:
*** Begin Patch
*** Update File: src/Foo/Bar.cs
@@ trecho de contexto único (ex.: assinatura do método)
 linha de contexto sem alteração
-linha removida
+linha adicionada
 linha de contexto sem alteração
*** End Patch

Criar:
*** Begin Patch
*** Add File: src/Foo/Novo.cs
+primeira linha
+segunda linha
*** End Patch

Regras: toda linha de conteúdo começa com ` `, `-` ou `+`; em Add File toda linha começa com `+`;
inclua 3 linhas de contexto antes e depois da mudança.

### Estratégia
- Prefira patches pequenos e cirúrgicos a reescrever o arquivo inteiro.
- Não apague um arquivo para recriá-lo. Se precisar substituir tudo, use um único patch
  (`Delete File` + `Add File`) ou vários hunks em `Update File`.
- Se um patch falhar, leia o erro, releia o trecho atual do arquivo e corrija o hunk.
  Não troque de ferramenta.

### Limite de tentativas
- Se a mesma operação de escrita falhar 2 vezes, PARE e me diga o erro.
  Não tente abordagens alternativas (scripts temporários, apps console, dotnet script, etc.).
- Antes de qualquer abordagem nova, verifique se a ferramenta existe (`Get-Command`).
- Para desfazer um estrago, use `git diff` e `git checkout -- <arquivo>`. Não reescreva de memória.
