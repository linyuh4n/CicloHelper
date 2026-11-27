# Matriz de permissões e limites

## 1. Princípio

Os agentes têm responsabilidades distintas, mas os agentes Codex herdam o sandbox e as permissões da sessão pai. Os arquivos TOML definem comportamento e instruções; não concedem isolamento de filesystem independente por agente.

A política efetiva deve ser configurada na sessão principal do Codex. Para restrição técnica por agente, usar sessão separada, checkout separado ou sandbox read-only quando disponível.

## 2. Matriz operacional

Legenda:
- **Permitido**: dentro da função normal.
- **Condicionado**: somente com delegação explícita e escopo definido.
- **Proibido**: não executar.

| Ação | Architect | Backend | Reviewer | QA | Frontend | Database |
|---|---|---|---|---|---|---|
| Ler repositório | Permitido | Permitido | Permitido | Permitido | Permitido | Permitido |
| Editar código backend | Proibido | Permitido | Proibido | Condicionado (testes) | Proibido | Proibido |
| Editar frontend | Proibido | Proibido | Proibido | Condicionado (testes) | Permitido | Proibido |
| Editar migrations/schema | Proibido | Condicionado (sem conflito) | Proibido | Proibido | Proibido | Permitido |
| Criar/editar testes | Proibido | Permitido (backend) | Proibido | Permitido | Permitido (frontend) | Permitido (persistência) |
| Editar ADR/plano | Permitido | Condicionado | Proibido | Condicionado (relatório QA) | Condicionado | Condicionado |
| Executar build/testes | Condicionado | Permitido | Condicionado (somente comandos read-only) | Permitido | Permitido | Permitido |
| Executar migration local descartável | Proibido | Condicionado | Proibido | Condicionado | Proibido | Permitido |
| Acessar produção | Proibido | Proibido | Proibido | Proibido | Proibido | Proibido |
| Ler secrets reais | Proibido | Proibido | Proibido | Proibido | Proibido | Proibido |
| Commit/push/merge/deploy | Proibido sem pedido | Proibido sem pedido | Proibido | Proibido | Proibido | Proibido |

## 3. Aprovação humana obrigatória

Exigir aprovação explícita do usuário antes de:
- migrations destrutivas, DROP, truncation, alteração irreversível ou backfill de risco;
- mudança de autenticação, autorização, MFA, sessão ou recuperação de conta;
- mudança de algoritmo, formato, chave, política de rotação ou crypto-shredding;
- alteração de retenção, exclusão, consentimento ou finalidade de dados;
- acesso a produção, deploy, rollback ou alteração de infraestrutura produtiva;
- inclusão/rotação/revogação de segredos;
- envio de e-mails reais em massa;
- mudança de domínio, DNS, Key Vault ou permissões cloud;
- commit, push, merge, release ou publicação.

## 4. Configuração recomendada da sessão principal

Para desenvolvimento normal:
- workspace limitado ao repositório;
- aprovação solicitada para operações fora do workspace;
- rede desabilitada por padrão, habilitada apenas quando necessária e aprovada;
- sem modo de bypass/irrestrito;
- sem credenciais de produção no ambiente local.

Para revisão independente:
- checkout separado do branch revisado;
- permissões read-only no filesystem, quando suportado;
- sem credenciais ou ferramentas de deploy;
- executar apenas comandos de inspeção/testes que não modifiquem o checkout.

## 5. Limitação importante do Code Reviewer

A frase "não edite arquivos" em `code-reviewer.toml` é uma instrução de comportamento, não uma barreira de segurança. Não alegar que o agente está tecnicamente em modo read-only se o sandbox pai permitir escrita. Para revisão realmente independente, usar um ambiente separado read-only.
