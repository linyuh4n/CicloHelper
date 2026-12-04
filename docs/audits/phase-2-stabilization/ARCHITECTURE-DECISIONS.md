# Architecture Decisions - Phase 2 Stabilization

Data: 2026-12-01
Versao: 1.0
Agente: Architect
Status: PLANEJAMENTO
---

## 1. Entendimento e Escopo

A estabilizacao da Fase 2 requer:

1. MED-002: Idempotency Key - Implementar idempotencia no endpoint de solicitacao de codigo por e-mail
2. NEW-001: Vulnerabilidades NuGet - Corrigir System.Security.Cryptography.Pkcs e SSH.NET
3. NEW-002: Testes Automatizados - Criar suite de testes para fluxo de autenticacao
4. NEW-003: Limpeza de Codigos - Rotina periodica de limpeza de EmailVerificationCodes
5. NEW-004: Navegacao Frontend - Substituir window.location.href por router
6. LOW-003: Auto-submit - Preservar decisao de UX
