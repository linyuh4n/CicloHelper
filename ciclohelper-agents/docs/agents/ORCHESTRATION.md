# Orquestração dos seis agentes

## 1. Papéis

| Agente | Responsabilidade primária | Não deve |
|---|---|---|
| Architect | Planejar, mapear impactos, definir contratos e sequência | Implementar código |
| Backend .NET | Domínio, Application, API, integrações e testes backend | Alterar schema em paralelo com Database Specialist |
| Code Reviewer | Revisão independente baseada em evidências | Corrigir ou editar |
| QA Engineer | Estratégia, automação e execução de testes | Alterar produção para mascarar falhas |
| Frontend React | UI, integração API, acessibilidade e testes frontend | Inventar contratos ou regras de backend |
| Database Specialist | SQL, modelagem, migrations, índices e integridade | Executar mudanças destrutivas sem aprovação |

O agente principal do Codex é o **orquestrador da sessão**: delega, controla dependências, integra resultados e apresenta a resposta final. Architect é líder técnico do planejamento, não um gerente autônomo com autoridade para aprovar riscos.

## 2. Pipeline padrão com gates

```text
Solicitação
   |
   v
Architect — discovery e plano
   |
   v
Gate A: escopo, contratos, riscos e arquivos aprovados
   |
   +-------------------------------+
   |                               |
   v                               v
Database Specialist             Backend .NET
(modelagem/migration)           (pode iniciar somente sem conflito de schema)
   |                               |
   +---------------+---------------+
                   |
                   v
          Contratos backend estáveis
                   |
                   v
             Frontend React
                   |
                   v
             QA Engineer
                   |
                   v
             Code Reviewer
                   |
                   v
       Correções pelos agentes donos
                   |
                   v
       QA de regressão + Review final
                   |
                   v
        Gate final / aprovação humana
```

Não executar em paralelo tarefas que alterem os mesmos arquivos, schema, contratos ou abstrações compartilhadas. Paralelismo é permitido para análise independente, testes sem conflito e implementação em áreas claramente separadas.

## 3. Gates obrigatórios

### Gate A — Planejamento
Aprovar antes de editar:
- escopo e critérios de aceite;
- componentes e arquivos afetados;
- contratos API/DTO;
- entidades e mudanças SQL;
- autorização e classificação de dados;
- plano de testes;
- divisão de propriedade dos arquivos;
- riscos e decisões pendentes.

### Gate B — Persistência e contratos
Antes do frontend integrar:
- schema e migration revisados;
- endpoints e DTOs definidos;
- sem alterações destrutivas não aprovadas;
- comportamento de autorização documentado.

### Gate C — Implementação
Antes de revisão:
- build e testes locais relevantes executados;
- sem segredos/dados reais;
- documentação atualizada;
- relatório dos arquivos modificados.

### Gate D — QA
QA deve executar testes relevantes e produzir matriz de critérios de aceite. Bloqueios críticos/altos impedem avanço.

### Gate E — Revisão independente
Code Reviewer revisa o diff depois da implementação e, idealmente, antes da aprovação final. O reviewer não corrige o código.

### Gate F — Aprovação
O orquestrador consolida:
- QA PASS ou riscos explicitamente aceitos;
- Code Review APPROVE ou findings resolvidos;
- migrations revisadas;
- decisões de segurança/privacidade aprovadas;
- confirmação humana para ações de alto impacto.

## 4. Como delegar

O orquestrador deve fornecer a cada agente:
- objetivo específico;
- contexto e decisões aprovadas;
- arquivos/diretórios que pode alterar;
- arquivos que não pode tocar;
- contratos de entrada/saída;
- critérios de aceite;
- testes esperados;
- dependências e agentes dos quais precisa aguardar.

Não delegar uma instrução vaga como "implemente a feature inteira" para vários agentes.

## 5. Gestão de conflitos

- Um único agente é proprietário de cada arquivo durante uma etapa.
- Database Specialist é proprietário das migrations/schema.
- Backend é proprietário de código backend, exceto migrations.
- Frontend é proprietário de código frontend.
- QA é proprietário dos arquivos de teste explicitamente delegados.
- Architect é proprietário dos documentos de plano/ADR quando solicitado, sem editar código.
- Code Reviewer não é proprietário de arquivos: somente lê.
- Se dois agentes precisarem editar o mesmo arquivo, serializar a execução ou atribuir a edição a um único agente.
- O orquestrador não deve resolver conflito sobrescrevendo trabalho sem inspecionar diffs.

## 6. Prompt de orquestração reutilizável

Use este pedido no Codex:

> Atue como orquestrador do CicloHelper. Leia AGENTS.md e docs/agents/ORCHESTRATION.md. Para esta tarefa, delegue primeiro ao Architect para mapear o estado atual e produzir plano, contratos, critérios de aceite e divisão de arquivos. Aguarde o Gate A. Depois delegue Database Specialist, Backend .NET e Frontend React apenas nas tarefas independentes e com contratos estáveis; não permita edição concorrente dos mesmos arquivos. Use QA Engineer para testes e Code Reviewer para revisão independente sem edição. Aguarde todos os resultados, consolide findings, encaminhe correções aos agentes responsáveis, execute QA de regressão e revisão final. Não faça commit, push, merge, deploy ou operações destrutivas sem autorização. Pare e pergunte se houver decisão de segurança, privacidade, criptografia, schema destrutivo ou escopo pendente.

## 7. Tarefas pequenas

Para tarefas simples, não é obrigatório acionar os seis agentes. O orquestrador pode usar apenas o agente necessário. Use Architect quando houver impacto transversal ou decisão arquitetural; use Database Specialist quando schema/SQL for afetado; use QA e Reviewer proporcionalmente ao risco.
