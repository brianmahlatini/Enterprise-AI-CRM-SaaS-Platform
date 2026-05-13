# Enterprise AI CRM SaaS Platform

An enterprise-grade fullstack portfolio project for a multi-tenant CRM SaaS platform inspired by Salesforce and HubSpot. Companies can register their own workspace, manage customers and sales workflows, use AI-assisted CRM actions, process subscription billing, receive real-time team updates, and run the full stack locally with Docker.

The project is intentionally split into separate backend and frontend folders:

- `backend/` - ASP.NET Core 10 Web API using Clean Architecture, CQRS, MediatR, EF Core, PostgreSQL, Redis, RabbitMQ, Hangfire, SignalR, OpenAI, Stripe, and S3.
- `frontend/` - Angular application using NgRx, RxJS, Angular Material, and TailwindCSS.

## Tech Stack

Backend:

- ASP.NET Core 10 Web API
- Entity Framework Core
- Clean Architecture
- CQRS with MediatR
- REST APIs
- SignalR WebSockets
- JWT authentication and refresh tokens
- RBAC authorization policies
- PostgreSQL
- Redis
- RabbitMQ
- Hangfire
- Stripe Billing and Checkout
- OpenAI integration
- AWS S3 upload tickets
- Serilog
- Prometheus metrics
- Grafana dashboards

Frontend:

- Angular
- NgRx Store
- RxJS
- Angular Material
- TailwindCSS
- Responsive dashboard shell
- Dockerized Nginx hosting

DevOps:

- Docker
- Docker Compose
- GitHub Actions
- Docker Hub-ready images
- Prometheus
- Grafana

## Project Structure

```text
.
+-- backend/
|   +-- Dockerfile
|   +-- EnterpriseAiCrm.sln
|   +-- src/
|       +-- Crm.Api/
|       |   +-- Program.cs
|       |   +-- appsettings.json
|       |   +-- Realtime/
|       |   |   +-- NotificationsHub.cs
|       |   +-- Crm.Api.csproj
|       +-- Crm.Application/
|       |   +-- Abstractions/
|       |   +-- Ai/
|       |   +-- Auth/
|       |   +-- Billing/
|       |   +-- Collaboration/
|       |   +-- Crm/
|       |   +-- Dashboard/
|       |   +-- Documents/
|       |   +-- Crm.Application.csproj
|       +-- Crm.Domain/
|       |   +-- Common/
|       |   +-- Crm/
|       |   +-- Identity/
|       |   +-- Tenants/
|       |   +-- Crm.Domain.csproj
|       +-- Crm.Infrastructure/
|           +-- Ai/
|           +-- Auth/
|           +-- Billing/
|           +-- Cache/
|           +-- Files/
|           +-- Messaging/
|           +-- Persistence/
|           +-- Tenancy/
|           +-- Crm.Infrastructure.csproj
+-- frontend/
|   +-- Dockerfile
|   +-- angular.json
|   +-- nginx.conf
|   +-- package.json
|   +-- tailwind.config.js
|   +-- src/
|       +-- main.ts
|       +-- styles.css
|       +-- app/
|           +-- app.component.ts
|           +-- app.routes.ts
|           +-- core/
|           +-- features/
|           |   +-- dashboard/
|           |   +-- login/
|           +-- state/
+-- deploy/
|   +-- grafana/
|   |   +-- provisioning/
|   +-- prometheus/
|       +-- prometheus.yml
+-- .github/
|   +-- workflows/
|       +-- ci.yml
+-- .env.example
+-- docker-compose.yml
+-- README.md
```

## Architecture Overview

The backend follows Clean Architecture:

```text
Crm.Domain
  Enterprise business concepts and rules.

Crm.Application
  Use cases, CQRS commands/queries, DTOs, and interfaces.

Crm.Infrastructure
  EF Core persistence, external service integrations, Redis, RabbitMQ, Stripe, OpenAI, S3, JWT.

Crm.Api
  HTTP endpoints, SignalR hubs, middleware, Swagger, auth policies, health checks.
```

Dependency direction:

```text
Crm.Api -> Crm.Application -> Crm.Domain
Crm.Api -> Crm.Infrastructure -> Crm.Application
```

The frontend is feature-first:

```text
core/
  API client, auth guard, auth interceptor.

features/
  login and dashboard screens.

state/
  NgRx state for CRM data.
```

## Implemented Features

### SaaS Multi-Tenancy

- Company registration creates a tenant workspace.
- Tenant-aware entities inherit from `TenantEntity`.
- Tenant ID is included in JWT claims.
- Tenant context is resolved from JWT or `X-Tenant-Id`.
- Customer, opportunity, note, notification, document, and team-message records are tenant-scoped.

### Authentication And Security

- Email/password registration and login.
- JWT access tokens.
- Persisted refresh tokens.
- Session records.
- RBAC policies:
  - `TenantAdmin`
  - `SalesUser`
- MFA setup command.
- Google OAuth handoff command.
- API rate limiting.
- Password hashing with BCrypt.

### CRM

- Customer management.
- Lead/customer lifecycle stage.
- AI lead score field.
- Opportunities and sales pipeline entity.
- Activity history entity.
- Customer notes/comments.
- Notifications.
- Team messages.

### AI Features

OpenAI integration is implemented through `IAiAssistant`.

Available AI methods:

- Lead scoring
- Sales email drafting
- Meeting summary generation

The implementation calls the OpenAI Responses API endpoint from infrastructure and keeps the application layer provider-agnostic.

### Stripe Billing

Stripe Billing integration includes:

- Subscription checkout session creation
- Monthly price ID
- Annual price ID
- Billing portal session creation
- Webhook endpoint
- Subscription activation on `checkout.session.completed`
- Subscription cancellation handling on `customer.subscription.deleted`

### Real-Time Features

SignalR hub:

```text
/hubs/notifications
```

Used for:

- Tenant notification groups
- Team message broadcasting
- Real-time dashboard/team updates

### Redis

Redis is used through a dashboard cache abstraction:

- Tenant dashboard summary caching
- API optimization
- Cache TTL support

### RabbitMQ

RabbitMQ is used through `IEventBus`.

Queues are intended for:

- Notification jobs
- Email processing
- AI task processing

### Hangfire

Hangfire runs inside the API container and uses PostgreSQL storage.

Configured recurring jobs:

- Daily report dispatch placeholder
- Subscription sync placeholder

Dashboard:

```text
http://localhost:8080/jobs
```

### AWS S3

S3 support is implemented with upload tickets:

- Tenant-specific storage keys
- Pre-signed upload URLs
- Company document metadata persisted in PostgreSQL

### Observability

- Serilog request logging
- `/metrics` endpoint for Prometheus
- Prometheus Docker service
- Grafana Docker service
- Health endpoint at `/health`

## Local Development

### Prerequisites

- Docker Desktop
- .NET 10 SDK
- Node.js 22+
- npm

Check versions:

```powershell
dotnet --version
node --version
npm --version
docker --version
```

### Environment Setup

Create `.env` from the example:

```powershell
Copy-Item .env.example .env
```

For local development, these values are enough for signup/login/database:

```env
POSTGRES_USER=crm
POSTGRES_PASSWORD=crm_dev_password
POSTGRES_DB=enterprise_crm

JWT_ISSUER=EnterpriseCrm
JWT_AUDIENCE=EnterpriseCrm.Web
JWT_SIGNING_KEY=local-dev-signing-key-change-before-production-123456
```

The local PostgreSQL connection details are:

```text
Host: localhost
Port: 5432
Database: enterprise_crm
Username: crm
Password: crm_dev_password
```

Inside Docker, the API connects to:

```text
Host=postgres;Port=5432;Database=enterprise_crm;Username=crm;Password=crm_dev_password
```

### Start The Full Stack

```powershell
docker compose up -d --build
```

Check services:

```powershell
docker compose ps
```

Check API health:

```powershell
Invoke-WebRequest -Uri http://localhost:8080/health -UseBasicParsing
```

Stop services:

```powershell
docker compose down
```

Stop and remove local database volumes:

```powershell
docker compose down -v
```

## Local URLs

| Service | URL |
|---|---|
| Angular frontend | `http://localhost:4200` |
| API | `http://localhost:8080` |
| Swagger | `http://localhost:8080/swagger` |
| Health | `http://localhost:8080/health` |
| Metrics | `http://localhost:8080/metrics` |
| Hangfire | `http://localhost:8080/jobs` |
| RabbitMQ Management | `http://localhost:15672` |
| Prometheus | `http://localhost:9090` |
| Grafana | `http://localhost:3000` |
| PostgreSQL | `localhost:5432` |
| Redis | `localhost:6379` |

RabbitMQ default login:

```text
Username: guest
Password: guest
```

Grafana default login:

```text
Username: admin
Password: admin
```

## First Run Flow

1. Start Docker:

   ```powershell
   docker compose up -d --build
   ```

2. Open:

   ```text
   http://localhost:4200
   ```

3. Create a workspace using the sign-up screen.

4. The API creates:

   - Tenant
   - Owner user
   - Tenant membership
   - Refresh token
   - Session record

5. The dashboard loads after registration.

The API automatically creates the PostgreSQL schema on startup with EF Core `EnsureCreatedAsync()`.

## Screenshots

### Workspace Signup

The first-run experience opens on the signup screen so a company can create its own tenant workspace.

![Workspace signup](docs/screenshots/workspace-signup.png)

### CRM Dashboard

After registration or login, the user lands on the CRM dashboard with metrics, customer records, billing actions, AI lead assistance, navigation, and logout.

![CRM dashboard](docs/screenshots/crm-dashboard.png)

### Customer Management

The customer workspace shows tenant CRM records, AI lead scoring, quick add actions, and the lead assistant panel.

![Customer management](docs/screenshots/customer-management.png)

### Sales Pipeline

The pipeline view presents opportunity stages, deal values, account names, and a board-style sales workflow.

![Sales pipeline](docs/screenshots/sales-pipeline.png)

### AI Assistant

The AI assistant view highlights account recommendations, next-best actions, and meeting-summary output for sales teams.

![AI assistant](docs/screenshots/ai-assistant.png)

### Billing And Subscriptions

The billing view connects the monthly and annual subscription plans to configured Stripe price IDs.

![Billing and subscriptions](docs/screenshots/billing-subscriptions.png)

## Environment Variables

### Required For Local Signup/Login

```env
POSTGRES_USER=crm
POSTGRES_PASSWORD=crm_dev_password
POSTGRES_DB=enterprise_crm

JWT_ISSUER=EnterpriseCrm
JWT_AUDIENCE=EnterpriseCrm.Web
JWT_SIGNING_KEY=local-dev-signing-key-change-before-production-123456
```

### AI

```env
OPENAI_API_KEY=
OPENAI_MODEL=gpt-5.4
```

Required only for:

- AI lead scoring
- AI email drafting
- AI meeting summaries

### Stripe

```env
STRIPE_SECRET_KEY=
STRIPE_WEBHOOK_SECRET=
STRIPE_MONTHLY_PRICE_ID=
STRIPE_ANNUAL_PRICE_ID=
```

Required only for:

- Subscription checkout
- Billing portal
- Webhook processing

Stripe notes:

- `STRIPE_SECRET_KEY` starts with `sk_test_` for test mode.
- `STRIPE_WEBHOOK_SECRET` starts with `whsec_`.
- Price IDs start with `price_`.
- For local webhooks, use Stripe CLI:

  ```powershell
  stripe listen --forward-to http://localhost:8080/api/stripe/webhook
  ```

### AWS S3

```env
AWS_REGION=us-east-1
AWS_S3_BUCKET=enterprise-crm-local
AWS_ACCESS_KEY_ID=
AWS_SECRET_ACCESS_KEY=
AWS_SESSION_TOKEN=
```

Required only for:

- Document upload tickets
- S3 attachment uploads

For normal IAM user access keys, `AWS_SESSION_TOKEN` stays empty.

### Google OAuth

```env
GOOGLE_CLIENT_ID=
GOOGLE_CLIENT_SECRET=
```

Optional for now. Email/password signup and login work without Google OAuth.

## API Endpoints

### Auth

```text
POST /api/auth/register-company
POST /api/auth/login
POST /api/auth/refresh
POST /api/auth/google
POST /api/auth/mfa/enable
```

### CRM

```text
GET  /api/customers
POST /api/customers
POST /api/customers/{customerId}/notes
```

### AI

```text
POST /api/ai/lead-score
```

### Billing

```text
POST /api/billing/checkout
POST /api/stripe/webhook
```

### Dashboard

```text
GET /api/dashboard/summary
```

### Collaboration

```text
POST /api/collaboration/messages
```

### Documents

```text
POST /api/documents/upload-ticket
```

### Realtime

```text
/hubs/notifications
```

## Running Backend Locally Without Docker

Start infrastructure only:

```powershell
docker compose up -d postgres redis rabbitmq
```

Run API:

```powershell
dotnet run --project backend/src/Crm.Api/Crm.Api.csproj
```

Build:

```powershell
dotnet build backend/EnterpriseAiCrm.sln
```

## Running Frontend Locally Without Docker

Install dependencies:

```powershell
cd frontend
npm install
```

Start dev server:

```powershell
npm start
```

Build:

```powershell
npm run build
```

The Docker frontend uses Nginx and proxies:

```text
/api  -> http://api:8080/api
/hubs -> http://api:8080/hubs
```

## CI/CD

GitHub Actions workflow:

```text
.github/workflows/ci.yml
```

The pipeline:

- Restores and builds the .NET backend.
- Installs and builds the Angular frontend.

Docker images are ready for Docker Hub publishing, though image push steps are intentionally not enabled by default.

## Troubleshooting

### 400 Request Header Or Cookie Too Large

This usually means the browser has a large cookie for `localhost`.

Fix:

1. Clear cookies/site data for `localhost`.
2. Hard refresh with `Ctrl + F5`.

The frontend Nginx config also includes larger header buffers:

```nginx
large_client_header_buffers 8 32k;
client_header_buffer_size 32k;
```

### API Is Not Healthy

Check logs:

```powershell
docker compose logs api --tail 100
```

Check database:

```powershell
docker compose ps postgres
```

### Rebuild Only The API

```powershell
docker compose build api
docker compose up -d --force-recreate api
```

### Rebuild Only The Frontend

```powershell
docker compose build frontend
docker compose up -d --force-recreate frontend
```

### Reset Local Database

This deletes all local data:

```powershell
docker compose down -v
docker compose up -d --build
```

### Browser Still Shows Old UI

Hard refresh:

```text
Ctrl + F5
```

Or clear site data for `localhost`.

## Security Notes

- Do not commit real `.env` secrets.
- `.env.example` should contain placeholders only.
- Rotate any secret that was pasted into chat, logs, or committed history.
- Use IAM roles instead of AWS access keys in production.
- Use Stripe test keys locally and live keys only in production secrets.
- Use a strong JWT signing key in production.

## Engineering Concepts Demonstrated

- Clean Architecture and dependency inversion
- CQRS and MediatR
- Multi-tenant SaaS data modeling
- Tenant-aware authentication and authorization
- Distributed system building blocks
- Dockerized local development
- Payment subscription architecture
- AI provider abstraction
- Real-time messaging
- Background processing
- External file storage
- Observability and health checks
- Cloud-ready environment configuration
