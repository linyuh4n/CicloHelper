# CicloHelper — Codex Multi-Agent Setup

Configuração de seis agentes especializados para trabalhar no repositório CicloHelper usando Codex.

## Estrutura

```text
AGENTS.md
.codex/
  config.toml
  agents/
    architect.toml
    backend-dotnet.toml
    code-reviewer.toml
    qa-engineer.toml
    frontend-react.toml
    database-specialist.toml
docs/
  agents/
    ORCHESTRATION.md
    PERMISSIONS.md
    WORKFLOWS.md
    HANDOFF-TEMPLATE.md
    DEFINITION-OF-DONE.md
```

## Instalação

1. Faça backup do `AGENTS.md` existente, se houver.
2. Copie o conteúdo de `AGENTS.md` para a raiz do repositório. Se já existir, mescle as regras; não substitua instruções válidas.
3. Copie a pasta `.codex/` para a raiz do repositório.
4. Copie `docs/agents/` para `docs/agents/`.
5. Abra/recarregue o repositório no Codex.
6. Peça ao Codex para listar os agentes disponíveis e confirmar que reconheceu os seis arquivos TOML.

A configuração em `.codex/agents/` é específica do projeto. Os arquivos de agente são TOML independentes e cada um define `name`, `description` e `developer_instructions`.

## Uso rápido

Exemplo de solicitação:

> Implemente [funcionalidade]. Siga `docs/agents/WORKFLOWS.md`. Use Architect para planejamento, Database Specialist para mudanças de persistência, Backend .NET e Frontend React para implementação paralela quando houver contratos estáveis, QA Engineer para testes e Code Reviewer para revisão independente. Aguarde cada gate, corrija os bloqueios e não considere concluído sem o Definition of Done.

## Importante: permissões

Os agentes personalizados herdam o sandbox e as permissões da sessão principal. Os TOMLs não criam permissões de filesystem independentes por agente. Portanto:
- Configure sandbox e aprovação na sessão principal do Codex.
- Não use modo irrestrito para tarefas normais.
- O Code Reviewer recebe instrução explícita de não editar.
- Para uma garantia técnica de somente leitura, execute a revisão em uma sessão/sandbox separada com acesso read-only ou em um checkout separado.
- A aprovação humana continua obrigatória para migrations destrutivas, mudanças de segurança, produção, segredos e exclusão de dados.

## Modelo de operação

O agente principal do Codex atua como orquestrador. O Architect é o responsável por produzir o plano técnico, mas não substitui o agente principal na coordenação dos subagentes.

Consulte:
- `docs/agents/ORCHESTRATION.md`
- `docs/agents/PERMISSIONS.md`
- `docs/agents/WORKFLOWS.md`
- `docs/agents/DEFINITION-OF-DONE.md`
