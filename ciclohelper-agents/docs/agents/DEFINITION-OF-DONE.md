# Definition of Done — CicloHelper

Uma tarefa só pode ser declarada concluída quando todos os itens aplicáveis forem verificados.

## Escopo e arquitetura
- [ ] Critérios de aceite atendidos.
- [ ] Implementação respeita AGENTS.md e ADRs.
- [ ] Nenhuma funcionalidade existente foi removida sem autorização.
- [ ] Contratos frontend/backend estão consistentes.
- [ ] Documentação atualizada.

## Segurança e privacidade
- [ ] Autenticação e autorização são verificadas no backend.
- [ ] Propriedade do recurso e isolamento multiusuário foram testados.
- [ ] Nenhum segredo ou dado sensível foi exposto em logs, fixtures ou respostas.
- [ ] Classificação e finalidade dos novos dados foram avaliadas.
- [ ] Criptografia e retenção seguem as decisões existentes.
- [ ] Acessos administrativos respeitam segregação de funções.

## Banco
- [ ] Migration incremental e revisada.
- [ ] Constraints e índices justificados.
- [ ] Estratégia de rollout/rollback documentada.
- [ ] Nenhuma operação destrutiva não aprovada.
- [ ] Integridade e concorrência testadas.

## Qualidade
- [ ] Build executado.
- [ ] Testes unitários executados.
- [ ] Testes de integração relevantes executados.
- [ ] Testes frontend/E2E executados quando aplicáveis.
- [ ] Lint/typecheck executados quando disponíveis.
- [ ] Regressões investigadas.
- [ ] QA produziu resultado.
- [ ] Code Review independente concluído.

## Entrega
- [ ] Arquivos alterados listados.
- [ ] Comandos e resultados informados.
- [ ] Riscos e limitações declarados.
- [ ] Aprovações pendentes explicitadas.
- [ ] Nenhum commit/push/deploy feito sem autorização.
