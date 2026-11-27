# Fluxos de trabalho do CicloHelper

## 1. Nova funcionalidade full-stack

1. Orquestrador solicita ao Architect discovery e plano.
2. Architect identifica módulos, estado atual, contratos, dados, riscos e critérios de aceite.
3. Gate A: usuário/orquestrador aprova escopo e decisões pendentes.
4. Se houver banco:
   - Database Specialist propõe modelo, constraints, índices e migration.
   - Backend aguarda o contrato de persistência.
5. Backend implementa domínio, aplicação, API e testes backend.
6. Frontend implementa UI após contratos estáveis.
7. QA valida critérios, regressões, autorização, erros e acessibilidade.
8. Code Reviewer revisa diff sem editar.
9. Correções retornam ao agente dono dos arquivos.
10. QA executa regressão; Reviewer confirma correções relevantes.
11. Orquestrador apresenta relatório e pendências para aprovação.

## 2. Mudança somente backend

- Architect se a mudança alterar arquitetura, domínio ou contrato público.
- Backend implementa e testa.
- Database Specialist se houver SQL/schema/migration.
- QA testa integração e regressão.
- Reviewer revisa diff.
- Frontend não é acionado se nenhum contrato/UI for afetado.

## 3. Mudança somente frontend

- Architect se houver impacto de navegação, design system ou fluxo transversal.
- Frontend implementa.
- QA valida componentes, jornada, acessibilidade e responsividade.
- Reviewer revisa segurança, estado, regressões e integração.
- Backend só é acionado se contrato/API precisar mudar.

## 4. Mudança de banco ou performance SQL

1. Architect descreve cenário e padrão de consulta.
2. Database Specialist analisa schema, query, cardinalidade, índices e plano de execução disponível.
3. Proposta inclui impacto de escrita, armazenamento, lock, rollout e rollback.
4. Aprovação humana para alterações destrutivas ou de alto risco.
5. Database Specialist implementa migration incremental e testes.
6. Backend adapta mapeamentos/consultas.
7. QA valida integridade e regressão.
8. Reviewer revisa migration e segurança.

Não criar índice "por intuição". Medir ou justificar a hipótese com o workload conhecido.

## 5. Correção de bug

- Orquestrador pode solicitar ao QA reprodução e evidências.
- Architect participa se a causa for transversal ou estrutural.
- Agente dono do componente corrige.
- QA cria teste de regressão reproduzível.
- Reviewer procura efeitos colaterais.
- Não ampliar escopo para refatoração geral.

## 6. Mudanças de segurança/privacidade

Obrigatório:
- Architect faz análise de impacto e identifica decisões.
- Especialista de implementação correspondente executa.
- QA cria testes negativos e de abuso.
- Code Reviewer faz revisão independente.
- Aprovação humana antes de aceitar mudança em autenticação, criptografia, isolamento, retenção ou exclusão.
- Não usar dados reais em testes.

## 7. Handoff padrão

Todo agente deve devolver:
- status: DONE / BLOCKED / NEEDS DECISION;
- resumo do que fez/analisou;
- arquivos alterados ou examinados;
- contratos e premissas;
- comandos/testes e resultados;
- riscos e pendências;
- próximo agente recomendado.

## 8. Condições para interromper

Parar e pedir decisão quando:
- requisito contradiz ADR ou decisão aprovada;
- mudança pode expor dados sensíveis;
- não há clareza sobre propriedade/consentimento/autorização;
- migration pode causar perda de dados;
- segredo/credencial real foi encontrado;
- integração externa exige credenciais ou ação não autorizada;
- escopo depende de comportamento não especificado;
- agente não consegue garantir compatibilidade com .NET/React/SQL existentes.
