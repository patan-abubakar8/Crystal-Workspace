# Crystal Workspace — System Architecture

> A multi-tenant SaaS HRMS platform with isolated per-tenant databases, subdomain routing, and a super-admin control plane.

---

## 1. High-Level Overview

```
┌─────────────────────────────────────────────────────────────────────┐
│                        PUBLIC INTERNET                              │
└──────────────────────────────┬──────────────────────────────────────┘
                               │
                    ┌──────────▼──────────┐
                    │   DNS / CDN Layer    │
                    │  *.crystal.com       │
                    │  (Cloudflare / Route53)│
                    └──────────┬──────────┘
                               │
              ┌────────────────┼────────────────┐
              │                │                │
   ┌──────────▼──────┐  ┌──────▼──────┐  ┌────▼────────────┐
   │  crystal.com     │  │ app.crystal  │  │ acme.crystal.com│
   │  Landing Site    │  │  .com        │  │ tenant-specific │
   │  (Marketing)     │  │ Super Admin  │  │ HRMS App        │
   └──────────────────┘  └─────────────┘  └─────────────────┘
              │                │                │
              └────────────────┼────────────────┘
                               │
                    ┌──────────▼──────────┐
                    │   API Gateway /      │
                    │   Reverse Proxy      │
                    │   (Nginx / Traefik)  │
                    └──────────┬──────────┘
                               │
              ┌────────────────┼────────────────┐
              │                │                │
   ┌──────────▼──────┐  ┌──────▼──────┐  ┌────▼────────────┐
   │  Landing API    │  │ Master API   │  │  Tenant API     │
   │  (contact/plans)│  │ (SaaS ctrl)  │  │  (HRMS core)    │
   └─────────────────┘  └──────┬───────┘  └────────┬────────┘
                               │                   │
                    ┌──────────▼──────┐   ┌────────▼────────┐
                    │   Master DB     │   │  Tenant DB Pool  │
                    │  (PostgreSQL)   │   │  (Per-company    │
                    │                 │   │   PostgreSQL DB) │
                    └─────────────────┘   └─────────────────┘
```

---

## 2. Domain & Routing Strategy

### Domain Structure
| URL | Purpose |
|---|---|
| `crystal.com` | Public landing / marketing site |
| `app.crystal.com` | Super Admin panel |
| `{company}.crystal.com` | Tenant HRMS workspace |
| `api.crystal.com` | Shared API gateway entry point |

### Subdomain Routing Flow
1. DNS wildcard `*.crystal.com` → points to the reverse proxy (Nginx/Traefik)
2. Reverse proxy inspects the `Host` header
3. If `crystal.com` or `www.crystal.com` → serves the **Landing site**
4. If `app.crystal.com` → routes to **Super Admin frontend**
5. If `{slug}.crystal.com` → middleware extracts `slug`, looks up tenant in **Master DB**, attaches `tenantId` to request context, routes to **Tenant API**

### Tenant Resolution Middleware
```
Request: acme.crystal.com/api/employees
  │
  ▼
Extract subdomain → "acme"
  │
  ▼
Query Master DB: SELECT * FROM tenants WHERE slug = 'acme' AND status = 'active'
  │
  ├── Not found → 404 "Workspace not found"
  ├── Suspended → 403 "Workspace suspended"
  └── Found → inject { tenantId, dbConnectionString } into request context
                │
                ▼
            Route to Tenant DB → handle request
```

---

## 3. Database Architecture

### 3.1 Master Database (Shared)
Single PostgreSQL database that controls the entire SaaS platform.

```
masterdb
├── tenants               ← registered companies / workspaces
├── plans                 ← subscription plans (configurable by super admin)
├── plan_features         ← feature flags per plan
├── subscriptions         ← tenant ↔ plan mapping + billing cycle
├── payments              ← payment history / invoices
├── super_admin_users     ← platform-level admins
├── support_tickets       ← tenant support requests
├── ticket_messages       ← conversation threads per ticket
├── onboarding_requests   ← "request a demo / trial" form submissions
├── audit_logs            ← super admin activity log
└── email_templates       ← configurable notification templates
```

#### Key Master DB Tables

**tenants**
```sql
id              UUID PRIMARY KEY
company_name    VARCHAR(255)
slug            VARCHAR(100) UNIQUE   -- subdomain key
custom_domain   VARCHAR(255)          -- optional CNAME
db_name         VARCHAR(100) UNIQUE   -- e.g. "tenant_acme"
db_host         VARCHAR(255)
status          ENUM('trial','active','suspended','cancelled')
plan_id         UUID FK → plans
trial_ends_at   TIMESTAMP
created_at      TIMESTAMP
owner_email     VARCHAR(255)
owner_name      VARCHAR(255)
max_users       INT                   -- from plan
```

**plans**
```sql
id              UUID PRIMARY KEY
name            VARCHAR(100)          -- Starter, Pro, Enterprise
price_monthly   DECIMAL(10,2)
price_yearly    DECIMAL(10,2)
max_users       INT
max_storage_gb  INT
features        JSONB                 -- dynamic feature flags
is_active       BOOLEAN
display_order   INT
created_at      TIMESTAMP
updated_at      TIMESTAMP
```

**plan_features** (normalized alternative to JSONB)
```sql
id          UUID PRIMARY KEY
plan_id     UUID FK → plans
feature_key VARCHAR(100)   -- e.g. "leave_management", "salary_management"
enabled     BOOLEAN
limit_value INT            -- e.g. max projects = 5
```

**subscriptions**
```sql
id              UUID PRIMARY KEY
tenant_id       UUID FK → tenants
plan_id         UUID FK → plans
billing_cycle   ENUM('monthly','yearly')
starts_at       TIMESTAMP
ends_at         TIMESTAMP
status          ENUM('active','past_due','cancelled')
payment_method  VARCHAR(100)
```

**support_tickets**
```sql
id          UUID PRIMARY KEY
tenant_id   UUID FK → tenants
subject     VARCHAR(255)
priority    ENUM('low','medium','high','critical')
status      ENUM('open','in_progress','resolved','closed')
created_by  VARCHAR(255)   -- email of tenant user
created_at  TIMESTAMP
```

---

### 3.2 Tenant Databases (Isolated)
Each tenant gets their own dedicated PostgreSQL database.

```
tenant_{slug}_db
├── users                 ← employees + managers + admins (tenant-scoped)
├── roles                 ← dynamic roles (fully configurable)
├── permissions           ← permission keys
├── role_permissions      ← role ↔ permission mapping
├── departments           ← org structure
├── designations          ← job titles
├── employees             ← employee master records
├── employee_documents    ← uploaded docs
├── attendance            ← daily check-in/out records
├── attendance_policies   ← rules per department
├── leaves                ← leave requests
├── leave_types           ← annual, sick, casual etc.
├── leave_policies        ← accrual rules
├── expenses              ← expense submissions
├── expense_categories    ← configurable categories
├── salaries              ← salary structures
├── payroll_runs          ← monthly payroll execution
├── assets                ← company assets assigned to employees
├── asset_requests        ← asset request workflow
├── projects              ← project management
├── project_members       ← project ↔ employee mapping
├── tasks                 ← project tasks
├── recruitment_jobs      ← job postings
├── job_applications      ← applicant records
├── interviews            ← interview scheduling
├── announcements         ← company-wide notices
├── ip_whitelist          ← allowed IPs for attendance
└── settings              ← tenant-level config (branding, timezone etc.)
```

---

### 3.3 Database Isolation Strategy
```
┌─────────────────────────────────────────┐
│           Master DB Server              │
│   masterdb (single shared database)     │
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│           Tenant DB Server(s)           │
│  ┌─────────────┐  ┌─────────────┐       │
│  │tenant_acme  │  │tenant_globex│  ...  │
│  └─────────────┘  └─────────────┘       │
└─────────────────────────────────────────┘
```

- Each tenant DB has its own credentials stored (encrypted) in the Master DB
- The API resolves the correct DB connection per request via the tenant middleware
- No cross-tenant queries are ever possible at the application layer
- DB connection pooling: PgBouncer per tenant DB (or dynamic pool management)

---

## 4. Application Layers

### 4.1 Landing Site (`crystal.com`)
**Tech:** React + Vite (or Next.js for SSR/SEO)

#### Pages
| Route | Content |
|---|---|
| `/` | Hero section + features overview |
| `/features` | Detailed feature breakdown |
| `/pricing` | Plans (fetched live from Master API) |
| `/contact` | Contact / demo request form |
| `/blog` | Optional content marketing |
| `/terms` | Terms of service |
| `/privacy` | Privacy policy |

#### Hero Section Content
```
Crystal Workspace
A Complete Productive Workspace

Manage your entire organization from one place —
projects, people, leaves, expenses, and payroll,
all under your own private workspace.

[Start Free Trial]  [Book a Demo]
```

#### Features Showcased
- Project Management (Gantt, Kanban, task tracking)
- Employee Management (profiles, documents, org chart)
- Leave Management (policies, requests, approvals)
- Expense Management (submissions, approvals, reports)
- Salary & Payroll Management (structures, payroll runs)
- Dynamic Role Creation (fully custom RBAC)
- Isolated Database per tenant (data privacy highlight)
- Custom Subdomain (`yourcompany.crystal.com`)

#### Plans Page
- Fetches plans from `GET /api/public/plans`
- Renders plan cards with feature lists dynamically
- Super admin can toggle plans on/off, change prices → landing page reflects immediately
- CTA per plan → "Get Started" → registration/onboarding flow

---

### 4.2 Super Admin Panel (`app.crystal.com`)
**Tech:** React + Vite (separate frontend)

#### Modules
| Module | Capabilities |
|---|---|
| **Dashboard** | Active tenants, MRR, new signups, ticket count |
| **Tenants** | List, view, suspend, activate, delete workspaces |
| **Plans** | Create / edit / delete plans, toggle features, set limits |
| **Subscriptions** | View billing status per tenant, extend trials |
| **Payments** | Revenue history, failed payments |
| **Support Tickets** | View, assign, reply, resolve tickets from all tenants |
| **Onboarding Requests** | Demo/trial requests from landing site |
| **Audit Logs** | All super admin actions timestamped |
| **Email Templates** | Edit transactional email content |
| **Settings** | Platform-level config (SMTP, Stripe keys, etc.) |

---

### 4.3 Tenant HRMS App (`{company}.crystal.com`)
**Tech:** React + Vite (current client codebase — refactored)

#### Role Hierarchy (Dynamic RBAC)
```
Super Admin (platform-level, in Master DB)
    └── Tenant Admin (company owner, full access to their workspace)
            ├── Manager (defined by tenant admin)
            ├── HR (defined by tenant admin)
            ├── Employee (default role)
            └── [Any custom role created by tenant admin]
```

#### Modules (feature-gated by plan)
- Dashboard (overview widgets)
- Employee Management
- Department & Designation Management
- Attendance (with IP restriction, policy engine)
- Leave Management (types, policies, requests, approval workflow)
- Expense Management (categories, submissions, approvals)
- Salary & Payroll
- Asset Management
- Recruitment (job posts, applications, interviews, offers)
- Project Management (Gantt, Kanban)
- Roles & Permissions (dynamic creation)
- Settings (branding, timezone, SMTP, subdomain)
- Support (raise tickets → goes to Master DB)

---

## 5. Backend API Architecture

### Structure
```
/server
  /master-api         ← controls platform (tenants, plans, billing)
  /tenant-api         ← HRMS functionality per tenant
  /landing-api        ← public endpoints (plans list, contact form)
```

Can be a **monorepo** with shared utilities, or separate microservices.
Recommended start: **monolith with internal routing**, split later if needed.

### API Routing by Subdomain
```
crystal.com/api/*         → Landing API (public, no auth)
app.crystal.com/api/*     → Master API (super admin JWT auth)
{slug}.crystal.com/api/*  → Tenant API (tenant user JWT auth)
```

### Authentication Strategy
| Layer | Method |
|---|---|
| Super Admin | JWT, stored in httpOnly cookie, 2FA recommended |
| Tenant Admin / Users | JWT with `tenantId` claim, httpOnly cookie |
| Public endpoints | No auth (rate-limited) |

JWT payload for tenant users:
```json
{
  "sub": "user-uuid",
  "tenantId": "tenant-uuid",
  "role": "admin",
  "permissions": ["employees:read", "leaves:approve"],
  "iat": 1234567890,
  "exp": 1234567890
}
```

---

## 6. Onboarding Flow (New Tenant)

```
1. Visitor hits crystal.com → clicks "Start Free Trial"
2. Fills registration form:
   - Company name
   - Desired subdomain (slug) → availability check
   - Owner name + email + password
   - Plan selection
3. Backend (Master API):
   a. Validates slug uniqueness
   b. Creates record in `tenants` table
   c. Creates new PostgreSQL database: tenant_{slug}
   d. Runs migrations on new tenant DB
   e. Creates default tenant admin user in tenant DB
   f. Seeds default roles, leave types, departments
   g. Sends welcome email with workspace URL
4. Tenant is redirected to {slug}.crystal.com
5. Logs in and completes company setup wizard
```

---

## 7. Project Folder Structure

```
crystal-workspace/
├── landing/                        # Public marketing site
│   ├── src/
│   │   ├── pages/
│   │   │   ├── HomePage.jsx        # Hero + features
│   │   │   ├── PricingPage.jsx     # Dynamic plans
│   │   │   ├── ContactPage.jsx
│   │   │   └── ...
│   │   ├── components/
│   │   └── ...
│   └── package.json
│
├── client/                         # Tenant HRMS app (current codebase)
│   ├── src/
│   │   ├── pages/
│   │   │   ├── AdminPages/
│   │   │   ├── ManagerPages/
│   │   │   └── ...
│   └── package.json
│
├── admin-panel/                    # Super admin frontend
│   ├── src/
│   │   ├── pages/
│   │   │   ├── TenantsPage.jsx
│   │   │   ├── PlansPage.jsx
│   │   │   ├── SupportPage.jsx
│   │   │   └── ...
│   └── package.json
│
├── server/                         # Backend (Node.js / Express or NestJS)
│   ├── src/
│   │   ├── master/                 # Master API controllers/services
│   │   │   ├── tenants/
│   │   │   ├── plans/
│   │   │   ├── billing/
│   │   │   ├── support/
│   │   │   └── superadmin/
│   │   ├── tenant/                 # Tenant HRMS API
│   │   │   ├── employees/
│   │   │   ├── leaves/
│   │   │   ├── attendance/
│   │   │   ├── salary/
│   │   │   ├── expenses/
│   │   │   ├── projects/
│   │   │   └── roles/
│   │   ├── landing/                # Public API
│   │   │   ├── plans.controller.js
│   │   │   └── contact.controller.js
│   │   ├── middleware/
│   │   │   ├── tenantResolver.js   # Subdomain → tenant DB lookup
│   │   │   ├── authGuard.js
│   │   │   └── featureGate.js      # Plan-based feature flags
│   │   ├── db/
│   │   │   ├── masterDb.js         # Master DB connection
│   │   │   ├── tenantDb.js         # Dynamic tenant DB connections
│   │   │   └── migrations/
│   │   └── utils/
│   └── package.json
│
├── infrastructure/                 # DevOps
│   ├── nginx/
│   │   └── nginx.conf              # Wildcard subdomain routing
│   ├── docker/
│   │   ├── docker-compose.yml
│   │   └── Dockerfile.*
│   └── migrations/
│       ├── master/                 # Master DB migration files
│       └── tenant/                 # Tenant DB migration template
│
└── architecture.md                 # This file
```

---

## 8. Feature Gating by Plan

The `featureGate` middleware checks the tenant's active plan before serving requests:

```
Request → tenantResolver → authGuard → featureGate → controller

featureGate:
  1. Load tenant's plan from cache (Redis) or Master DB
  2. Check if requested feature key is enabled in plan_features
  3. If disabled → 403 { error: "Feature not available on your plan. Upgrade to access." }
  4. If enabled → next()
```

Feature keys:
```
leave_management
expense_management
salary_management
recruitment
project_management
asset_management
ip_restriction
custom_roles
advanced_reports
api_access
```

---

## 9. Data Privacy & Security

| Concern | Solution |
|---|---|
| Tenant data isolation | Separate PostgreSQL database per tenant, no shared tables |
| Cross-tenant access | Impossible at app layer — tenantId always scoped from subdomain |
| Credentials at rest | Tenant DB credentials encrypted (AES-256) in Master DB |
| Passwords | Bcrypt hashed, never stored in plain text |
| JWT secrets | Per-tenant signing secret (optional) or platform-wide secret |
| Data export | Tenant admin can export their full DB as backup |
| Data deletion | On cancellation, tenant DB is archived then deleted after 30 days |
| IP restriction | Tenants can whitelist IPs for attendance actions |
| HTTPS | Enforced at CDN/proxy layer, HSTS enabled |
| Rate limiting | Per-IP and per-tenant rate limits at API gateway |

---

## 10. Infrastructure & Deployment

```
┌────────────────────────────────────────────────────────┐
│                      Cloud (AWS / GCP)                 │
│                                                        │
│  ┌─────────────┐   ┌──────────────┐  ┌─────────────┐  │
│  │  Cloudfront │   │ Load Balancer│  │   Redis      │  │
│  │  / CDN      │──▶│ (ALB/Nginx)  │  │ (Sessions,   │  │
│  │  Static     │   └──────┬───────┘  │  Feature     │  │
│  │  Assets     │          │          │  Cache)       │  │
│  └─────────────┘   ┌──────▼───────┐  └─────────────┘  │
│                    │  App Servers  │                   │
│                    │  (Node.js     │                   │
│                    │   containers) │                   │
│                    └──────┬───────┘                   │
│                           │                           │
│              ┌────────────┴──────────────┐            │
│              │                           │            │
│   ┌──────────▼──────┐       ┌────────────▼──────┐    │
│   │   Master DB      │       │  Tenant DB Cluster │    │
│   │   PostgreSQL     │       │  PostgreSQL        │    │
│   │   (RDS)          │       │  (RDS / per-schema │    │
│   └──────────────────┘       │   or per-instance) │    │
│                              └────────────────────┘    │
│                                                        │
│  ┌────────────────────────────────────────────────┐    │
│  │  File Storage: S3 (per-tenant bucket/prefix)   │    │
│  └────────────────────────────────────────────────┘    │
└────────────────────────────────────────────────────────┘
```

---

## 11. Tech Stack Summary

| Layer | Technology |
|---|---|
| Landing site | React + Vite (or Next.js for SEO) |
| Tenant HRMS frontend | React + Vite (current codebase) |
| Super Admin frontend | React + Vite |
| Backend | Node.js + Express (or NestJS) |
| Master DB | PostgreSQL |
| Tenant DBs | PostgreSQL (isolated per tenant) |
| ORM | Prisma or Knex.js (dynamic DB switching) |
| Cache / Sessions | Redis |
| File storage | AWS S3 (per-tenant prefix) |
| Auth | JWT + httpOnly cookies |
| Email | SendGrid / Nodemailer |
| Payments | Stripe |
| Reverse proxy | Nginx (wildcard subdomain) |
| Containerization | Docker + Docker Compose |
| DNS | Cloudflare (wildcard `*.crystal.com`) |

---

## 12. Implementation Phases

### Phase 1 — Foundation
- [ ] Landing site (Hero, Features, Pricing, Contact)
- [ ] Master DB schema + migrations
- [ ] Tenant provisioning API (register → create DB → seed)
- [ ] Subdomain routing middleware
- [ ] Basic auth (tenant login/register)

### Phase 2 — Core HRMS
- [ ] Employee management
- [ ] Department & roles (dynamic RBAC)
- [ ] Attendance (with IP restriction)
- [ ] Leave management

### Phase 3 — Financial Layer
- [ ] Expense management
- [ ] Salary & payroll

### Phase 4 — Growth Features
- [ ] Recruitment module
- [ ] Project management (Gantt + Kanban)
- [ ] Asset management

### Phase 5 — Platform Maturity
- [ ] Super admin panel (full)
- [ ] Plan management + feature gating
- [ ] Stripe billing integration
- [ ] Support ticket system
- [ ] Tenant data export / backup
- [ ] Analytics & reporting
