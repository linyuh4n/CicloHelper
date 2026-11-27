# Auditoria de Arquitetura - Fase 2

**Agente:** Architect  
**Data:** 2026-11-27  
**Status:** CONCLUIDO

---

## 1. Arquivos Analisados

- src/CicloHelper.API/Program.cs - Configuracao da aplicacao, middleware, CORS, Rate Limiting, Swagger
- src/CicloHelper.API/Controllers/AuthController.cs - Endpoints de autenticacao
- src/CicloHelper.Application/Authentication/ - Camada de aplicacao (Commands, Interfaces, Errors)
- src/CicloHelper.Domain/Authentication/ - Entidades de dominio (User, EmailVerificationCode, Enums)
- src/CicloHelper.Infrastructure/Authentication/ - Implementacoes (Repositories, Services, AltchaService, SessionService)
- src/CicloHelper.Contracts/Authentication/ - DTOs publicos da API
- src/CicloHelper.Infrastructure/Migrations/ - Migrations EF Core
- src/CicloHelper.Web/src/components/auth/ - Componentes React de autenticacao
- docker/docker-compose.yml + docker/.env - Configuracao de infraestrutura

---

## 2. Arquitetura Encontrada

### 2.1 Clean Architecture + Modular Monolith
A solucao segue corretamente a separacao em camadas:
- **Domain**: Entidades, Value Objects, Enums, regras de negocio puras
- **Application**: Use Cases (Commands/Queries via MediatR), Interfaces, Validacoes
- **Infrastructure**: EF Core, Repositories, Servicos externos (Resend, ALTCHA), SessionService
- **API**: Controllers finos, Middleware, Configuracao de DI, Swagger, Health Checks
- **Contracts**: DTOs publicos desacoplados das entidades
- **Web**: React + TypeScript + Vite, organizado por features

### 2.2 Padrao BFF Implementado
- Sessao gerenciada exclusivamente pelo backend via cookies HttpOnly, Secure, SameSite=Strict
- Frontend nao recebe tokens, JWTs ou segredos
- Autenticacao via SignInAsync / SignOutAsync do ASP.NET Core Identity (Cookie Authentication)
- Rotacao de session_id a cada login (claim customizada)

### 2.3 Fluxo de Autenticacao Passwordless
1. Frontend: GET /api/v1/auth/captcha-config -> Verifica se ALTCHA habilitado
2. Frontend: GET /api/v1/auth/altcha/challenge -> Obtem challenge (se habilitado)
3. Frontend: POST /api/v1/auth/email/request-code -> Envia e-mail + ALTCHA payload
4. Backend: Valida ALTCHA (se habilitado) -> Gera codigo CSPRNG 6 digitos -> Hash HMAC-SHA256 -> Persiste -> Envia via Resend
5. Frontend: POST /api/v1/auth/email/verify-code -> Valida codigo (timing-safe) -> Marca como usado atomicamente
6. Backend: GetOrCreateUser -> Cria sessao (cookie) -> Retorna UserId + Role
7. Frontend: GET /api/v1/auth/session -> Verifica sessao ativa

### 2.4 Separacao Admin vs Usuario Comum
- UserRole.Admin bloqueado no fluxo de email-code (AuthErrors.AdminNotAllowed)
- Autenticacao administrativa preservada (nao analisada pois fora do escopo da Fase 2)

---

## 3. Problemas Identificados

### 3.1 CRITICAL - Configuracao ALTCHA Hardcoded no Frontend
**Arquivo:** src/CicloHelper.Web/src/components/auth/LoginForm.tsx linha 15
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ||  http://localhost:8081;
**Problema:** Fallback hardcoded para localhost:8081 - deveria falhar se nao configurado, ou usar relative path.

### 3.2 HIGH - CodeVerificationForm.tsx Usa URL Hardcoded Errada
**Arquivo:** src/CicloHelper.Web/src/components/auth/CodeVerificationForm.tsx linha 12
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || https://localhost:7001;
**Problema:** 
- URL incorreta (7001 vs 8081 da API)
- HTTPS hardcoded em desenvolvimento local
- Deveria usar a mesma variavel de ambiente do LoginForm

### 3.3 HIGH - AltchaWidget Carrega Script Externo via CDN
**Arquivo:** src/CicloHelper.Web/src/components/auth/AltchaWidget.tsx linha 84
script.src = https://cdn.jsdelivr.net/npm/altcha@3.6.0/dist/external/altcha.min.js;
**Problema:**
- Dependencia externa em runtime (CDN) - risco de supply chain attack
- CSP script-src precisaria permitir cdn.jsdelivr.net
- Nao funciona offline / em redes restritas
- Versao fixa @3.6.0 sem verificacao de integridade (SRI)

### 3.4 MEDIUM - Rate Limiting Global vs Auth
**Arquivo:** src/CicloHelper.API/Program.cs linhas 45-65
options.GlobalLimiter = PartitionedRateLimiter.Create... (100/min/IP)
options.AddFixedWindowLimiter(auth, options => { PermitLimit = 5; Window = 1min; }); // 5/min/IP
**Problema:** Rate limiting auth aplicado via [EnableRateLimiting(auth)] no controller, mas:
- Nao ha rate limiting por conta/email (apenas por IP)
- Ataque de enumeracao de email pode contornar via IPs diferentes
- Backend tem limite de 3 req/hora por email, mas rate limiting de IP nao protege contra botnet

### 3.5 MEDIUM - CORS Configuration
**Arquivo:** src/CicloHelper.API/Program.cs linhas 110-130
var corsOrigins = builder.Configuration[CORS_ALLOWED_ORIGINS] ?? Environment.GetEnvironmentVariable(CORS_ALLOWED_ORIGINS);
**Problema:** Em Production, Cors:UseProductionPolicy deve ser true + CORS_ALLOWED_ORIGINS configurado. Se nao estiver, CORS nao sera aplicado corretamente.

### 3.6 MEDIUM - Health Check de DB Pode Travar
**Arquivo:** src/CicloHelper.API/Program.cs linha 32
builder.Services.AddHealthChecks().AddDbContextCheck<ApplicationDbContext>();
**Problema:** Health check /health inclui DB check que pode travar se conexao falhar. Health check live deveria ser apenas liveness (sem dependencias externas).

### 3.7 LOW - Swagger Security Scheme Inadequado
**Arquivo:** src/CicloHelper.API/Program.cs linhas 75-88
options.AddSecurityDefinition(Bearer, ...); // JWT Bearer
**Problema:** API usa Cookie Authentication (BFF), nao JWT Bearer. Swagger mostra auth scheme errado.

---

## 4. Riscos Arquiteturais

| Risco | Severidade | Mitigacao |
|-------|------------|-----------|
| CDN externo para ALTCHA | HIGH | Hospedar script localmente + SRI |
| URL hardcoded no frontend | HIGH | Falhar se VITE_API_BASE_URL nao definido |
| Rate limiting apenas por IP | MEDIUM | Adicionar rate limiting por email/conta no backend (ja existe 3/hora) |
| Health check inclui DB | MEDIUM | Separar liveness (sem DB) de readiness (com DB) |
| Swagger mostra JWT Bearer | LOW | Remover ou configurar para Cookie Auth |

---

## 5. Evidencias de Conformidade

- Clean Architecture respeitada (camadas isoladas, Domain sem dependencias externas)
- BFF pattern implementado corretamente (cookies HttpOnly, sem tokens no frontend)
- Separacao Admin/User preservada
- Problem Details RFC 9457 implementado
- Correlation ID em requests/responses
- Logging estruturado com Serilog
- Configuracao via Environment Variables / Azure Key Vault ready
- Migrations EF Core versionadas
- DTOs separados das entidades (Contracts project)

---

## 6. Recomendacoes

1. CRITICAL: Corrigir CodeVerificationForm.tsx para usar VITE_API_BASE_URL sem fallback HTTPS hardcoded
2. CRITICAL: Remover fallback hardcoded localhost:8081 do LoginForm.tsx - exigir variavel de ambiente
3. HIGH: Baixar e hospedar altcha.min.js localmente + adicionar SRI hash
4. HIGH: Atualizar Swagger para documentar Cookie Authentication (remover Bearer JWT)
5. MEDIUM: Separar health checks: /health/live (sem DB) vs /health/ready (com DB)
6. MEDIUM: Validar que Cors:UseProductionPolicy=true em Production com CORS_ALLOWED_ORIGINS configurado
7. LOW: Considerar rate limiting adicional por email no nivel de middleware (complementar ao existente no handler)

---

## 7. Criterios de Aceite - Status

| Criterio | Status |
|----------|--------|
| BFF implementado | PASS |
| Clean Architecture | PASS |
| Separacao Admin/User | PASS |
| Configuracao externalizada | PASS |
| Sem tokens no frontend | PASS |
| Frontend URLs configuraveis | FAIL (hardcoded) |
| ALTCHA sem CDN externo | FAIL |
| Swagger correto | FAIL |

---

**Veredito do Architect:** APPROVED WITH CONDITIONS - Correcoes de frontend (URLs hardcoded, CDN ALTCHA) sao obrigatorias antes de producao.
